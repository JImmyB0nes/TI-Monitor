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

    /// <summary>Wartezeit fuer diesen Start: nur beim Autostart (--tray), sonst sofort.</summary>
    public static TimeSpan For(bool startedByAutostart, int configuredSeconds) =>
        startedByAutostart ? TimeSpan.FromSeconds(Math.Clamp(configuredSeconds, 0, MaxSeconds)) : TimeSpan.Zero;

    /// <summary>
    /// Nach Ablauf der Wartezeit: starten, sobald ein Netzwerk da ist – spaetestens nach
    /// <see cref="MaxNetworkWait"/>, damit die Ueberwachung nie dauerhaft ausbleibt.
    /// </summary>
    public static bool ReadyToStart(TimeSpan elapsed, TimeSpan delay, bool networkAvailable) =>
        elapsed >= delay && (networkAvailable || elapsed >= delay + MaxNetworkWait);
}
