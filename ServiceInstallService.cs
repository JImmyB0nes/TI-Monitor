using System.Diagnostics;
using System.IO;
using System.Text;

namespace TIMonitor;

/// <summary>
/// Bringt TI-Monitor als TaskScheduler-Auftrag beim Rechnerstart unter – damit die App
/// weitermonitoringt, auch wenn nach einem Neustart niemand angemeldet ist.
///
/// Bewusst kein echter Windows-Dienst: Die App braucht einen Desktop (Tray-Symbol, Fenster)
/// und ihre Konnektor-Kennwoerter sind ueber DPAPI an das Benutzerprofil gebunden. Ein Dienst
/// in Session 0 koennte beides nicht. Der Auftrag laeuft deshalb unter einem ganz normalen
/// Benutzeraccount – nur eben ohne dass jemand angemeldet sein muss.
/// </summary>
public static class ServiceInstallService
{
    /// <summary>Name des TaskScheduler-Auftrags. Einmal installiert, bleibt er dieser Name.</summary>
    public const string TaskName = "TI-Monitor";

    /// <summary>
    /// Startargument der App im Dienstbetrieb. Es faehrt ausschliesslich die Ueberwachung hoch,
    /// ohne Fenster und ohne Tray-Symbol – beides waere in einer nicht sichtbaren Sitzung nutzlos.
    /// </summary>
    public const string ServiceArgument = "--service";

    /// <summary>
    /// Windows-Zahl fuer den Benutzer, der den Auftrag ausfuehren soll – "wer bin ich gerade".
    /// Der Domainteil gehoert dazu, weil Windows den reinen Anzeigenamen nicht zuverlaessig
    /// einem Konto zuordnet.
    /// </summary>
    public static string CurrentUser =>
        (Environment.UserDomainName + "\\" + Environment.UserName).Replace("\\\\", "\\", StringComparison.Ordinal);

    /// <summary>Steht der Auftrag im TaskScheduler?</summary>
    public static bool IsInstalled()
    {
        var (exit, output) = Run($"/Query /TN \"{TaskName}\"");
        return exit == 0 && output.Contains(TaskName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Startargument fuer die erhoehte Hilfsinstanz, die den Auftrag anlegt. Dahinter folgt der
    /// Name der Pipe, ueber die sie Benutzer und Kennwort abholt – das Kennwort steht nie auf
    /// einer Befehlszeile (sichtbar fuer andere Prozesse und in Prozess-Protokollen).
    /// </summary>
    public const string RegisterArgument = "--register-service-task";

    /// <summary>Wie der Auftrag aussieht (I/O-frei, testbar).</summary>
    public sealed record TaskPlan(string ExePath, string Arguments, string User)
    {
        /// <summary>Normale Rechte: die Ueberwachung braucht keine Administratorrechte, und die
        /// EXE liegt in einem vom Benutzer beschreibbaren Ordner (sonst Rechteausweitung).</summary>
        public const int RunLevelLimited = 0;   // TASK_RUNLEVEL_LUA
        public const int TriggerBoot = 8;       // TASK_TRIGGER_BOOT
        public const int LogonPassword = 1;     // TASK_LOGON_PASSWORD
        public const int CreateOrUpdate = 6;    // TASK_CREATE_OR_UPDATE
        /// <summary>Kein Zeitlimit – schtasks setzte sonst 72 Stunden, danach endete der Dauerbetrieb.</summary>
        public const string NoTimeLimit = "PT0S";
    }

    public static TaskPlan BuildPlan(string exePath, string user) => new(exePath, ServiceArgument, user);

    /// <summary>Legt den Auftrag an. Falsche Kennwoerter und fehlende Rechte kommen als Text zurück.</summary>
    public static (bool Ok, string Message) Install(string user, string password)
    {
        var exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "TIMonitor.exe");
        var plan = BuildPlan(exe, user);

        try
        {
            TaskRegistration.Register(plan, password);
            return (true, "Der Auftrag laeuft beim naechsten Rechnerstart.");
        }
        catch (Exception ex) when (TaskRegistration.IsAccessDenied(ex))
        {
            // Ein Auftrag beim Rechnerstart braucht Administratorrechte. Die App faehrt mit
            // "asInvoker" – also eine erhoehte Hilfsinstanz starten, statt still zu scheitern.
            return ElevatedRegistration.Run(exe, user, password);
        }
        catch (Exception ex)
        {
            return (false, TaskRegistration.Describe(ex));
        }
    }

    /// <summary>Entfernt den Auftrag wieder. Leerlauf ist kein Fehler – danach ist er nicht mehr da.</summary>
    public static (bool Ok, string Message) Uninstall()
    {
        var (exit, output) = Run($"/Delete /TN \"{TaskName}\" /F");
        if (exit == 0)
            return (true, "Der Auftrag ist entfernt.");

        if (LooksDenied(exit, output))
        {
            var (elevatedExit, _) = RunElevated($"/Delete /TN \"{TaskName}\" /F");
            if (elevatedExit == 0 || !IsInstalled())
                return (true, "Der Auftrag ist entfernt.");
            return (false, "Die Nachfrage nach erhohten Rechten wurde abgebrochen. Der Auftrag bleibt bestehen.");
        }

        return (false, DescribeFailure(output, exit));
    }

    /// <summary>Führt schtasks.exe aus und faengt beide Ausgaben ein. Uebergeben wird der
    /// fertige Befehl einschliesslich des Befehlsteils – hier wird nichts mehr vorangesetzt.</summary>
    private static (int Exit, string Output) Run(string arguments)
    {
        try
        {
            var start = new ProcessStartInfo("schtasks.exe", arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            using var process = Process.Start(start);
            if (process is null)
                return (-1, "schtasks.exe konnte nicht gestartet werden.");

            // Beiden Stream leeren, damit der Prozess nicht in einer vollen Pipe stecken bleibt.
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            process.WaitForExit(15_000);
            var text = (stdout.Result ?? "") + (stderr.Result ?? "");
            return (process.HasExited ? process.ExitCode : -1, text);
        }
        catch (Exception ex)
        {
            return (-1, ex.Message);
        }
    }

    /// <summary>
    /// Denselben Befehl mit erhohten Rechten, also mit UAC-Nachfrage. Eine Rueckmeldung
    /// ueber die Ausgabe ist hier nicht moeglich – die Erhoehung fuehrt einen eigenen
    /// Prozess heraus, dessen Ausgabe nicht zurueckfliesst. Ob es geklappt hat, zeigt der
    /// Blick auf den Taskplaner.
    /// </summary>
    private static (int Exit, string Output) RunElevated(string arguments)
    {
        try
        {
            var start = new ProcessStartInfo("schtasks.exe", arguments)
            {
                UseShellExecute = true,
                Verb = "runas",
                CreateNoWindow = true
            };
            using var process = Process.Start(start);
            if (process is null)
                return (-1, "Der erhoerte Taskplaner-Befehl konnte nicht gestartet werden.");
            process.WaitForExit(120_000);
            return (process.HasExited ? process.ExitCode : -1, "");
        }
        catch (Exception ex)
        {
            // Abbruch der UAC-Nachfrage ist kein Fehler, sondern eine Entscheidung.
            return (-1, ex.Message);
        }
    }

    /// <summary>Sieht nach, ob die Absage von fehlenden Rechten stammt – dann lohnt die Nachfrage.</summary>
    private static bool LooksDenied(int exit, string output)
    {
        if (exit == 0)
            return false;
        return output.Contains("access is denied", StringComparison.OrdinalIgnoreCase)
            || output.Contains("zugriff verweigert", StringComparison.OrdinalIgnoreCase)
            || output.Contains("access denied", StringComparison.OrdinalIgnoreCase)
            || output.Contains("requested operation requires elevation", StringComparison.OrdinalIgnoreCase);
    }

    private static string DescribeFailure(string output, int exit)
    {
        var line = output.Split('\n').FirstOrDefault(l => !string.IsNullOrWhiteSpace(l))?.Trim();
        if (!string.IsNullOrEmpty(line))
            return line;
        return "Der Auftrag konnte nicht angelegt werden (Fehler " + exit + ").";
    }
}

/// <summary>
/// Legt den Auftrag ueber die Taskplaner-Schnittstelle an (COM "Schedule.Service"). Benutzer
/// und Kennwort gehen direkt an den Taskplaner, nicht ueber eine Befehlszeile.
/// </summary>
internal static class TaskRegistration
{
    public static void Register(ServiceInstallService.TaskPlan plan, string password)
    {
        var type = Type.GetTypeFromProgID("Schedule.Service")
                   ?? throw new InvalidOperationException("Der Windows-Taskplaner ist nicht verfuegbar.");
        dynamic service = Activator.CreateInstance(type)!;
        service.Connect();
        dynamic folder = service.GetFolder("\\");
        dynamic definition = service.NewTask(0);

        definition.RegistrationInfo.Description =
            "TI-Monitor: Konnektor-Ueberwachung beim Rechnerstart, auch ohne Anmeldung.";
        definition.Principal.LogonType = ServiceInstallService.TaskPlan.LogonPassword;
        definition.Principal.RunLevel = ServiceInstallService.TaskPlan.RunLevelLimited;
        definition.Settings.ExecutionTimeLimit = ServiceInstallService.TaskPlan.NoTimeLimit;
        definition.Settings.DisallowStartIfOnBatteries = false;
        definition.Settings.StopIfGoingOnBatteries = false;
        definition.Settings.StartWhenAvailable = true;
        definition.Settings.MultipleInstances = 2; // TASK_INSTANCES_IGNORE_NEW

        definition.Triggers.Create(ServiceInstallService.TaskPlan.TriggerBoot);
        dynamic action = definition.Actions.Create(0); // TASK_ACTION_EXEC
        action.Path = plan.ExePath;
        action.Arguments = plan.Arguments;
        action.WorkingDirectory = Path.GetDirectoryName(plan.ExePath) ?? "";

        folder.RegisterTaskDefinition(ServiceInstallService.TaskName, definition,
            ServiceInstallService.TaskPlan.CreateOrUpdate, plan.User, password,
            ServiceInstallService.TaskPlan.LogonPassword, Type.Missing);
    }

    /// <summary>E_ACCESSDENIED: fehlende Administratorrechte.</summary>
    public static bool IsAccessDenied(Exception ex) =>
        ex is UnauthorizedAccessException ||
        ex is System.Runtime.InteropServices.COMException { HResult: unchecked((int)0x80070005) };

    public static string Describe(Exception ex) => ex switch
    {
        System.Runtime.InteropServices.COMException { HResult: unchecked((int)0x8007052E) } =>
            "Benutzername oder Kennwort ist falsch.",
        System.Runtime.InteropServices.COMException { HResult: unchecked((int)0x80070569) } =>
            "Dem Konto fehlt das Recht \"Als Batchauftrag anmelden\" (lokale Sicherheitsrichtlinie).",
        _ => "Der Auftrag konnte nicht angelegt werden: " + ex.Message
    };
}

/// <summary>
/// Erhoehte Hilfsinstanz fuer das Anlegen des Auftrags. Das Kennwort geht ueber eine lokale
/// Pipe, nie ueber die Befehlszeile. Abholen darf es nur der Prozess, den diese Instanz selbst
/// gestartet hat – geprueft ueber die Prozess-ID des Gegenuebers.
/// </summary>
internal static class ElevatedRegistration
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromMinutes(2);

    public static (bool Ok, string Message) Run(string exe, string user, string password)
    {
        var pipeName = "TIMonitor-Register-" + Guid.NewGuid().ToString("N");
        Process? helper;
        try
        {
            using var pipe = new System.IO.Pipes.NamedPipeServerStream(pipeName, System.IO.Pipes.PipeDirection.Out, 1,
                System.IO.Pipes.PipeTransmissionMode.Byte, System.IO.Pipes.PipeOptions.Asynchronous);
            helper = Process.Start(new ProcessStartInfo(exe, $"{ServiceInstallService.RegisterArgument} {pipeName}")
            {
                UseShellExecute = true,
                Verb = "runas"
            });
            if (helper is null)
                return (false, "Die erhoehte Hilfsinstanz konnte nicht gestartet werden.");

            var connect = pipe.WaitForConnectionAsync();
            if (!connect.Wait(ConnectTimeout))
                return (false, "Die erhoehte Hilfsinstanz hat sich nicht gemeldet.");
            if (!PipeClient.IsProcess(pipe, helper.Id))
                return (false, "Unerwartete Gegenstelle an der Pipe – Abbruch, das Kennwort wurde nicht uebergeben.");

            var payload = RegistrationPayload.Encode(user, password);
            pipe.Write(payload, 0, payload.Length);
            pipe.Flush();
            pipe.WaitForPipeDrain();
            Array.Clear(payload);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // UAC-Nachfrage abgebrochen.
            return (false, "Die Nachfrage nach erhoehten Rechten wurde abgebrochen. Ohne sie laesst "
                           + "sich der Auftrag nicht anlegen.");
        }
        catch (Exception ex)
        {
            return (false, "Der Auftrag konnte nicht angelegt werden: " + ex.Message);
        }

        using (helper)
        {
            helper.WaitForExit(120_000);
            if (helper.HasExited && helper.ExitCode == 0)
                return (true, "Der Auftrag laeuft beim naechsten Rechnerstart.");
            // Nur ein Exit-Code 0 ist Erfolg. Ein schon vorhandener Auftrag aendert daran nichts –
            // er behaelt dann seine alten Angaben (z. B. das alte Kennwort).
            return (false, "Der Auftrag konnte nicht angelegt werden – Kennwort und Kontorechte pruefen (Details in error.log)."
                           + (ServiceInstallService.IsInstalled() ? " Ein frueher angelegter Auftrag besteht weiter mit seinen alten Angaben." : ""));
        }
    }

    /// <summary>Seite der erhoehten Hilfsinstanz: holt Benutzer und Kennwort ab und legt an.</summary>
    public static int RunHelper(string pipeName)
    {
        try
        {
            using var pipe = new System.IO.Pipes.NamedPipeClientStream(".", pipeName, System.IO.Pipes.PipeDirection.In);
            pipe.Connect(30_000);
            using var buffer = new MemoryStream();
            pipe.CopyTo(buffer);
            var (user, password) = RegistrationPayload.Decode(buffer.ToArray());
            var exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "TIMonitor.exe");
            TaskRegistration.Register(ServiceInstallService.BuildPlan(exe, user), password);
            return 0;
        }
        catch (Exception ex)
        {
            App.LogUnhandled("RegisterServiceTask", ex);
            return 1;
        }
    }
}

/// <summary>Benutzer und Kennwort fuer die Pipe: Laenge + UTF-8, ohne Trennzeichen-Raten.</summary>
internal static class RegistrationPayload
{
    public static byte[] Encode(string user, string password)
    {
        var u = Encoding.UTF8.GetBytes(user);
        var p = Encoding.UTF8.GetBytes(password);
        var result = new byte[8 + u.Length + p.Length];
        BitConverter.GetBytes(u.Length).CopyTo(result, 0);
        u.CopyTo(result, 4);
        BitConverter.GetBytes(p.Length).CopyTo(result, 4 + u.Length);
        p.CopyTo(result, 8 + u.Length);
        return result;
    }

    public static (string User, string Password) Decode(byte[] data)
    {
        var userLength = BitConverter.ToInt32(data, 0);
        if (userLength < 0 || 8 + userLength > data.Length)
            throw new InvalidDataException("Ungueltige Daten an der Pipe.");
        var user = Encoding.UTF8.GetString(data, 4, userLength);
        var passwordLength = BitConverter.ToInt32(data, 4 + userLength);
        if (passwordLength < 0 || 8 + userLength + passwordLength != data.Length)
            throw new InvalidDataException("Ungueltige Daten an der Pipe.");
        return (user, Encoding.UTF8.GetString(data, 8 + userLength, passwordLength));
    }
}

/// <summary>Prozess-ID des Gegenuebers einer Named Pipe.</summary>
internal static class PipeClient
{
    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetNamedPipeClientProcessId(Microsoft.Win32.SafeHandles.SafePipeHandle pipe, out uint processId);

    public static bool IsProcess(System.IO.Pipes.NamedPipeServerStream pipe, int expectedProcessId) =>
        GetNamedPipeClientProcessId(pipe.SafePipeHandle, out var pid) && pid == (uint)expectedProcessId;
}
