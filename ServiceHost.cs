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
    private Mutex? _appMutex;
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
        _monitor = new ConnectorMonitor(settingsProvider);
        _timer = new System.Threading.Timer(_ => Check(), null, LogonInterval, Timeout.InfiniteTimeSpan);
    }

    /// <summary>
    /// Startet die Ueberwachung. Der eigentliche Rhythmus steckt im Monitor.
    /// Laeuft bereits eine Anzeige, ist nichts zu tun – die uebernimmt ja schon.
    /// </summary>
    public void Start()
    {
        _appMutex = App.TryAcquireAppMutex();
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
        var mutex = Interlocked.Exchange(ref _appMutex, null);
        if (mutex is null)
            return;
        try { mutex.ReleaseMutex(); } catch { /* ignore */ }
        try { mutex.Dispose(); } catch { /* ignore */ }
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
/// Erkennt, ob ein Mensch am Rechner angekommen ist. Der Dienst laeuft in Sitzung 0, die
/// Anmeldung legt eine eigene Sitzung an. Der Sprung ist die zuverlaessigste Anzeige, die
/// dafuer ohne eigene Hilfsmittel auskommt.
/// </summary>
internal static class LogonWatch
{
    [DllImport("wtsapi32.dll", SetLastError = true)]
    private static extern uint WTSGetActiveConsoleSessionId();

    /// <summary>Wert, den Windows liefert, wenn kein Mensch an der Konsole sitzt.</summary>
    internal const uint NoConsoleSession = 0xFFFFFFFF;

    /// <summary>
    /// Laeuft jemand an der Konsole? Als reine Entscheidung, damit der Ablauf ohne
    /// Windows-Aufruf testbar bleibt.
    /// </summary>
    internal static bool Decide(uint consoleSessionId, int ownSessionId) =>
        consoleSessionId != NoConsoleSession && consoleSessionId != (uint)ownSessionId;

    public static bool IsSomeoneAtTheConsole()
    {
        try
        {
            return Decide(WTSGetActiveConsoleSessionId(), Process.GetCurrentProcess().SessionId);
        }
        catch
        {
            // Nicht zu entscheiden heisst: nichts abgeben. Lieber weiterueberwacht.
            return false;
        }
    }
}
