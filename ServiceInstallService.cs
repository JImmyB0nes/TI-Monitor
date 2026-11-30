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
    /// Baut den vollen Befehl, der den Auftrag anlegt – einschliesslich des Befehlsteils
    /// "/Create". Ausgelagert, damit der Ablauf ohne TaskScheduler-Zugriff testbar bleibt:
    /// Trigger beim Rechnerstart, das Kennwort des Benutzers, und die App mit
    /// <see cref="ServiceArgument"/>.
    ///
    /// Der Befehlsteil gehoert hierher und nicht an den Aufruf: frueher setzte ihn
    /// beides, und "schtasks" wies den doppelten /Create zurueck – der Auftrag liess
    /// sich nie anlegen. Einmal hingestellt, einmal benutzt.
    /// </summary>
    public static string BuildCreateCommand(string exePath, string user, string password)
    {
        var executable = $"/TR \"\\\"{exePath}\\\" {ServiceArgument}\"";
        return string.Join(' ',
            "/Create",
            $"/TN \"{TaskName}\"",
            "/SC ONSTART",
            "/RU", Quote(user),
            "/RP", Quote(password),
            "/RL HIGHEST",
            executable);
    }

    /// <summary>Legt den Auftrag an. Falsche Kennwoerter und fehlende Rechte kommen als Text zurück.</summary>
    public static (bool Ok, string Message) Install(string user, string password)
    {
        var exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "TIMonitor.exe");
        var arguments = BuildCreateCommand(exe, user, password);

        var (exit, output) = Run(arguments);
        if (exit == 0)
            return (true, "Der Auftrag laeuft beim naechsten Rechnerstart.");

        // Ein Auftrag, der ohne Anmeldung laeuft, darf nur ein erhohter Prozess anlegen.
        // Die App faehrt mit "asInvoker" – also einmal nachfragen, statt still zu scheitern.
        if (LooksDenied(exit, output))
        {
            var (elevatedExit, _) = RunElevated(arguments);
            if (elevatedExit == 0 || IsInstalled())
                return (true, "Der Auftrag laeuft beim naechsten Rechnerstart.");
            return (false, "Die Nachfrage nach erhohten Rechten wurde abgebrochen. Ohne sie laesst "
                           + "sich der Auftrag nicht anlegen.");
        }

        return (false, DescribeFailure(output, exit));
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

    /// <summary>Anfuehrungszeichen fuer ein Argument, das Leerzeichen enthalten kann.</summary>
    private static string Quote(string value) => value.Contains(' ') ? "\"" + value + "\"" : value;
}
