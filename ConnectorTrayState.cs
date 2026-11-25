namespace TIMonitor;

/// <summary>
/// Zustand des Konnektors, wie ihn Tray-Symbol und Tooltip zeigen (I/O-frei, testbar).
/// </summary>
public static class ConnectorTrayState
{
    /// <summary>Eingerichtet heisst: Ueberwachung aktiv und Aufrufkontext vollstaendig.</summary>
    public static bool IsSetUp(ConnectorSettings settings) => settings.Enabled && settings.IsConfigured;

    public enum State
    {
        NotSetUp,
        /// <summary>Eingerichtet, aber Hintergrundueberwachung aus – kein Datenstand zu erwarten.</summary>
        MonitoringOff,
        Querying,
        Unreachable,
        /// <summary>Konnektor erreichbar, lehnt aber ab (Konfiguration, Rechte, Zertifikat).</summary>
        Rejected,
        Ok
    }

    public static State Classify(ConnectorSettings settings, bool hasSnapshot, bool hasError, bool errorIsConfiguration)
    {
        if (!IsSetUp(settings))
            return State.NotSetUp;
        if (!settings.MonitoringEnabled)
            return State.MonitoringOff;
        if (hasError)
            return errorIsConfiguration ? State.Rejected : State.Unreachable;
        return hasSnapshot ? State.Ok : State.Querying;
    }

    /// <summary>"Erreichbar": gruen/rot nur mit Befund, sonst neutral (kein falsches Rot).</summary>
    public static bool? Reachable(State state) => state switch
    {
        State.Ok or State.Rejected => true,
        State.Unreachable => false,
        _ => null
    };
}
