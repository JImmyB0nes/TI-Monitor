using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace TIMonitor;

/// <summary>
/// Betrieb ohne Fenster und ohne Tray-Symbol, wie ihn die TaskScheduler-Aufgabe beim
/// Rechnerstart braucht. Der Rechner ist dann nicht angemeldet, ein Desktop waere leer.
///
/// Der Monitorkern selbst braucht kein Fenster – er zaehlt seine Abrufe ueber eigene
/// Task-Schleifen. Was fehlt, ist die Oberflaeche, an der er haengt. Diese Klasse faehrt
/// die Ueberwachung deshalb direkt an.
///
/// Sobald jemand am Rechner ankommt, gibt die Ueberwachung auf und die App faehrt
/// herunter. Der Grund ist die Reihenfolge bei der Anmeldung: Die App startet dort mit
/// Fenster und Tray-Symbol und versucht zuerst, die Singleton-Muetze zu bekommen. Haelte
/// dieser Rechner sie fest, wuerde die Anmeldung ablehnen, ohne dass jemand ueberwacht –
/// der Nutzer faende nichts vor. Die Uebergabe laeuet deshalb so: Die Anmeldung sieht
/// den Dienst, weckt ihn, und uebernimmt die Muetze, sobald er sie frei gibt.
/// </summary>
public sealed class ServiceHost : IDisposable
{
    /// <summary>
    /// Wie oft geprueft wird, ob jemand am Schirm ist. Kurz, damit die Uebergabe bei der
    /// Anmeldung nicht an einem Dienst festhaelt, der gerade erst nachschaut.
    /// </summary>
    private static readonly TimeSpan LogonInterval = TimeSpan.FromSeconds(2);

    private readonly ConnectorMonitor _monitor;

    /// <summary>Vollstaendig genannt: "Timer" steht sonst zwischen Threading und WindowsForms.</summary>
    private readonly System.Threading.Timer _timer;
    private readonly Action _onStepDown;
    private readonly object _lock = new();
    private MutexKeeper? _appMutex;
    private Mutex? _serviceMarker;
    private bool _disposed;
    private bool _steppedDown;

    /// <param name="settingsProvider">Einstellungen, aus denen die Ueberwachung lebt.</param>
    /// <param name="onStepDown">
    /// Aufgerufen, sobald ein Nutzer am Schirm angemeldet ist und die Ueberwachung abgeben soll.
    /// </param>
    public ServiceHost(Func<AppSettings> settingsProvider, Action onStepDown)
    {
        _onStepDown = onStepDown;
        // Keine sichtbare Sitzung: Warnungen nicht als gemeldet verbuchen (siehe CanNotify).
        _monitor = new ConnectorMonitor(settingsProvider) { CanNotify = false };
        _timer = new System.Threading.Timer(_ => Check(), null, LogonInterval, Timeout.InfiniteTimeSpan);
    }

    /// <summary>
    /// Startet die Ueberwachung. Der eigentliche Rhythmus steckt im Monitor.
    /// Laeuft bereits eine Anzeige, ist nichts zu tun – die uebernimmt ja schon.
    /// </summary>
    public void Start()
    {
        _appMutex = MutexKeeper.TryAcquire();
        RegisterServicePresence();

        // Nur uebernehmen, wer die Muetze bekam. Laeuft schon eine Anzeige, wurde die
        // Ueberwachung dort gerade gesteuert – sie zwaehren und dann zweimal zu warnen,
        // waere der schlechteste Ausgang, den dieser Pfad nehmen kann.
        if (_appMutex is not null)
            _monitor.Restart(force: true);

        _timer.Change(LogonInterval, Timeout.InfiniteTimeSpan);
    }

    /// <summary>Ein Pruefschritt: Ist jemand am Schirm, Ueberwachung abgeben und herunterfahren.</summary>
    private void Check()
    {
        if (_disposed)
            return;

        try
        {
            if (LogonWatch.IsSomeoneAtTheConsole())
                StepDown();
        }
        catch
        {
            // Ein Fehlschlag beim Abgeben darf die Ueberwachung nicht zum Stillstand bringen.
            // Der naechste Durchlauf versucht es erneut.
        }
        finally
        {
            if (!_disposed)
                _timer.Change(LogonInterval, Timeout.InfiniteTimeSpan);
        }
    }

    /// <summary>
    /// Stellt die Ueberwachung still und gibt die Muetze frei. Rueckhaelfig, damit ein
    /// Wecken durch die Anmeldung und der Blick auf den angemeldeten Nutzer nicht
    /// durcheinander kommen.
    /// </summary>
    private void StepDown()
    {
        lock (_lock)
        {
            if (_steppedDown)
                return;
            _steppedDown = true;
        }

        // Erst die Ueberwachung stillstellen, dann die Muetze freigeben – damit die
        // uebernehmende Instanz nicht mitten im Umzug zugreift.
        _monitor.Stop();
        DisposeQuietly(ref _serviceMarker);
        ReleaseAppMutex();
        _onStepDown();
    }

    /// <summary>
    /// Meldet der Welt, dass hier ein Dienst ueberwacht. Solange der Name besteht, weiss eine
    /// spaetere Anmeldung, dass sich ein Abwarten auf die Muetze lohnt, statt einfach
    /// abzulehnen. An derselben Stelle wie der Rest der App, damit beide denselben Bereich
    /// treffen.
    /// </summary>
    private void RegisterServicePresence()
    {
        // Der Dienst kennt den Bereich der App nicht – er hat die Muetze nie angelegt. Also
        // nachsehen, wo eine liegt, und denselben Bereich fuer das Zeichen waehlen. Sonst
        // uebersieht eine spaetere Anmeldung die Uebergabe, weil sie im anderen Bereich sucht.
        foreach (var ns in new[] { @"Global\", @"Local\" })
        {
            try
            {
                // Nicht besitzend anlegen: haelt schon eine andere Dienstinstanz das
                // Zeichen, wuerde eine besitzende Anlage bis zur Freigabe blockieren.
                _serviceMarker = new Mutex(initiallyOwned: false, ServiceHandoff.MarkerName(ns), out _);
                App.SyncObjectNamespace = ns;
                return;
            }
            catch
            {
                // Bereich versperrt – naechster Versuch.
            }
        }
        _serviceMarker = null;
    }

    private void ReleaseAppMutex()
    {
        var keeper = Interlocked.Exchange(ref _appMutex, null);
        keeper?.Release();
    }

    private static void DisposeQuietly(ref Mutex? target)
    {
        var value = Interlocked.Exchange(ref target, null);
        if (value is null)
            return;
        try { value.Dispose(); } catch { /* ignore */ }
    }


    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed)
                return;
            _disposed = true;
        }

        _timer.Dispose();
        _monitor.Dispose();
        DisposeQuietly(ref _serviceMarker);
        ReleaseAppMutex();
    }
}

/// <summary>
/// Erkennt, ob sich das Konto, unter dem der Dienst laeuft, angemeldet hat – an der Konsole
/// oder per Remotedesktop. Dann startet dort die App mit Fenster und uebernimmt. Andere Konten
/// (z. B. Fernwartung) zaehlen nicht: dort laeuft TI-Monitor in der Regel nicht, und der Dienst
/// soll weiter ueberwachen. Der Anmeldebildschirm hat keinen Benutzer und zaehlt ebenfalls nicht.
/// </summary>
internal static class LogonWatch
{
    /// <summary>Eine Sitzung, wie Windows sie meldet (I/O-frei fuer die Entscheidung).</summary>
    internal readonly record struct Session(int Id, bool Active, string? UserName, string? Domain = null);

    /// <summary>
    /// Ist ausser der eigenen eine aktive Sitzung desselben Kontos da? Als reine Entscheidung,
    /// damit der Ablauf ohne Windows-Aufruf testbar bleibt.
    /// </summary>
    internal static bool Decide(IEnumerable<Session> sessions, int ownSessionId, string ownUser, string? ownDomain) =>
        sessions.Any(s => s.Id != ownSessionId && s.Active && IsSameAccount(s, ownUser, ownDomain));

    private static bool IsSameAccount(Session s, string ownUser, string? ownDomain) =>
        !string.IsNullOrWhiteSpace(s.UserName)
        && string.Equals(s.UserName, ownUser, StringComparison.OrdinalIgnoreCase)
        && (string.IsNullOrWhiteSpace(s.Domain) || string.IsNullOrWhiteSpace(ownDomain)
            || string.Equals(s.Domain, ownDomain, StringComparison.OrdinalIgnoreCase));

    private static bool _failureLogged;

    public static bool IsSomeoneAtTheConsole()
    {
        try
        {
            return Decide(EnumerateSessions(), Process.GetCurrentProcess().SessionId,
                Environment.UserName, Environment.UserDomainName);
        }
        catch (Exception ex)
        {
            // Nicht zu entscheiden heisst: nichts abgeben. Lieber weiterueberwacht – aber einmal
            // protokollieren, damit eine dauerhaft fehlschlagende Abfrage auffaellt.
            if (!_failureLogged)
            {
                _failureLogged = true;
                App.LogUnhandled("LogonWatch", ex);
            }
            return false;
        }
    }

    private const int WtsActive = 0;
    private const int WtsUserName = 5;
    private const int WtsDomainName = 7;
    private const uint NoConsoleSession = 0xFFFFFFFF;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WtsSessionInfo
    {
        public int SessionId;
        public IntPtr WinStationName;
        public int State;
    }

    [DllImport("wtsapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool WTSEnumerateSessionsW(IntPtr server, int reserved, int version, out IntPtr sessions, out int count);

    [DllImport("wtsapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool WTSQuerySessionInformationW(IntPtr server, int sessionId, int infoClass, out IntPtr buffer, out int bytes);

    [DllImport("wtsapi32.dll")]
    private static extern void WTSFreeMemory(IntPtr memory);

    [DllImport("kernel32.dll")]
    private static extern uint WTSGetActiveConsoleSessionId();

    private static string? Query(int sessionId, int infoClass)
    {
        if (!WTSQuerySessionInformationW(IntPtr.Zero, sessionId, infoClass, out var buffer, out _))
            return null;
        try { return Marshal.PtrToStringUni(buffer); }
        finally { WTSFreeMemory(buffer); }
    }

    private static List<Session> EnumerateSessions()
    {
        var result = new List<Session>();
        if (!WTSEnumerateSessionsW(IntPtr.Zero, 0, 1, out var list, out var count))
        {
            // Aufzaehlung verweigert: Rueckfall auf die Konsolensitzung. Scheitert auch das,
            // gilt es als Fehler (protokolliert), nicht als "niemand da".
            var console = WTSGetActiveConsoleSessionId();
            if (console == NoConsoleSession)
                return result;
            var user = Query((int)console, WtsUserName);
            if (user is null)
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Sitzungen konnten nicht abgefragt werden.");
            result.Add(new Session((int)console, true, user, Query((int)console, WtsDomainName)));
            return result;
        }
        try
        {
            var size = Marshal.SizeOf<WtsSessionInfo>();
            for (var i = 0; i < count; i++)
            {
                var info = Marshal.PtrToStructure<WtsSessionInfo>(list + i * size);
                result.Add(new Session(info.SessionId, info.State == WtsActive,
                    Query(info.SessionId, WtsUserName), Query(info.SessionId, WtsDomainName)));
            }
        }
        finally
        {
            WTSFreeMemory(list);
        }
        return result;
    }
}

/// <summary>
/// Haelt die App-Muetze auf einem eigenen Thread. Ein Mutex gehoert dem Thread, der ihn
/// erworben hat – Freigeben von einem anderen Thread (hier: dem Pruef-Timer) wirft und liess
/// die Muetze bis zum Prozessende belegt. Erwerb und Freigabe laufen deshalb beide hier.
/// </summary>
internal sealed class MutexKeeper
{
    private readonly ManualResetEventSlim _release = new(false);
    private readonly Thread _thread;

    private MutexKeeper(Thread thread) => _thread = thread;

    /// <summary>Erwirbt die App-Muetze; null, wenn eine andere Instanz sie haelt.</summary>
    public static MutexKeeper? TryAcquire()
    {
        var acquired = new ManualResetEventSlim(false);
        Mutex? mutex = null;
        MutexKeeper? keeper = null;
        var thread = new Thread(() =>
        {
            mutex = App.TryAcquireAppMutex();
            acquired.Set();
            if (mutex is null)
                return;
            keeper!._release.Wait();
            try { mutex.ReleaseMutex(); } catch { /* ignore */ }
            try { mutex.Dispose(); } catch { /* ignore */ }
        })
        {
            IsBackground = true,
            Name = "TI-Monitor App-Muetze"
        };
        keeper = new MutexKeeper(thread);
        thread.Start();
        acquired.Wait();
        return mutex is null ? null : keeper;
    }

    /// <summary>Gibt die Muetze frei und wartet kurz, bis das geschehen ist.</summary>
    public void Release()
    {
        _release.Set();
        _thread.Join(TimeSpan.FromSeconds(2));
    }
}
