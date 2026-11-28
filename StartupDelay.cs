namespace TIMonitor;

/// <summary>
/// Verzoegerter Start der Ueberwachung beim Windows-Autostart (I/O-frei, testbar). Direkt nach
/// der Anmeldung steht das Netz oft noch nicht – ohne Wartezeit kaeme ein Fehlalarm
/// "Konnektor nicht erreichbar", obwohl nur der PC noch nicht so weit war.
/// </summary>
public static class StartupDelay
{
    public const int DefaultSeconds = 45;
    public const int MaxSeconds = 600;

    /// <summary>So lange wird nach der Wartezeit hoechstens noch auf ein Netzwerk gewartet.</summary>
    public static readonly TimeSpan MaxNetworkWait = TimeSpan.FromMinutes(2);

    /// <summary>Wartezeit in Sekunden – auf denselben Wert geklemmt wie <see cref="For"/>.</summary>
    public static int SecondsOf(bool startedByAutostart, int configuredSeconds) =>
        startedByAutostart ? Math.Clamp(configuredSeconds, 0, MaxSeconds) : 0;

    /// <summary>Wartezeit fuer diesen Start: nur beim Autostart (--tray), sonst sofort.</summary>
    public static TimeSpan For(bool startedByAutostart, int configuredSeconds) =>
        TimeSpan.FromSeconds(SecondsOf(startedByAutostart, configuredSeconds));

    /// <summary>
    /// Vergangene Zeit seit dem Start der Wartezeit. Reine Tick-Rechnung (Environment.TickCount64):
    /// monotonisch und unabhaengig davon, ob Windows die Uhrzeit nach dem Boot nachtraeglich
    /// umstellt. Der Aufrufer hoelt startTick und nowTick aus TickCount64.
    /// </summary>
    public static TimeSpan ElapsedSince(long startTick, long nowTick) =>
        TimeSpan.FromMilliseconds(nowTick - startTick);

    /// <summary>
    /// Steht die Wartezeit auf 0 Sekunden, muss nach einer Einstellungaenderung nicht erst der
    /// naechste Takt abgewartet werden – die Ueberwachung kann sofort anlaufen.
    /// </summary>
    public static bool ShouldStartRightAway(bool startedByAutostart, int configuredSeconds) =>
        SecondsOf(startedByAutostart, configuredSeconds) == 0;

    /// <summary>
    /// Nach Ablauf der Wartezeit: starten, sobald ein Netzwerk da ist – spaetestens nach
    /// <see cref="MaxNetworkWait"/>, damit die Ueberwachung nie dauerhaft ausbleibt.
    /// </summary>
    public static bool ReadyToStart(TimeSpan elapsed, TimeSpan delay, bool networkAvailable) =>
        elapsed >= delay && (networkAvailable || elapsed >= delay + MaxNetworkWait);
}
