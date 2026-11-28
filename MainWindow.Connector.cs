using System.Windows;
using Drawing = System.Drawing;

namespace TIMonitor;

/// <summary>Konnektor-Ueberwachung, Konnektor-Fenster und Tray-Status.</summary>
public partial class MainWindow
{
    private ConnectorMonitor? _connectorMonitor;
    private ConnectorWindow? _connectorWindow;

    public ConnectorMonitor ConnectorMonitor =>
        _connectorMonitor ??= CreateConnectorMonitor();

    private ConnectorMonitor CreateConnectorMonitor()
    {
        var monitor = new ConnectorMonitor(() => _settings);
        monitor.Updated += () => Dispatcher.BeginInvoke(UpdateTrayStatus);
        return monitor;
    }

    private System.Windows.Threading.DispatcherTimer? _startupDelayTimer;

    /// <summary>Monotonischer Beginn der Wartezeit in Ticks (Environment.TickCount64).</summary>
    private long _startupDelayStartTick;

    private void InitializeConnector()
    {
        if (StartupDelay.SecondsOf(App.StartedInTray, _settings.AutostartDelaySeconds) > 0 && ConnectorTrayState.IsSetUp(_settings.Connector))
            StartMonitoringDelayed();
        else
        {
            ConnectorMonitor.Restart();
            UpdateTrayStatus();
        }

        // Ohne Einrichtung gibt es nichts zu ueberwachen – gleich die Einrichtung zeigen,
        // sonst sitzt nach der Installation nur ein graues Symbol im Infobereich.
        if (!ConnectorTrayState.IsSetUp(_settings.Connector) && !App.StartedInTray)
            Dispatcher.BeginInvoke(OpenConnectorWindow, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
    }

    /// <summary>
    /// Autostart: erst nach der Wartezeit und mit Netzwerk abfragen. Das Tray-Symbol zeigt
    /// derweil, wann es losgeht; "Jetzt abfragen" startet sofort.
    ///
    /// Die Wartezeit wird in jedem Takt neu aus den Einstellungen geholt und die verstrichene
    /// Zeit monotonisch gemessen. Zwei fruehere Schwachstellen sind damit behoben:
    /// 1. "DateTime.Now" – nach dem Boot stellt die Windows-Zeitsynchronisation die Wall-Clock
    ///    haeufig erst nachtraeglich um; der Countdown waere dann schlicht falsch.
    /// 2. Der geschlossene Wert – wer die Wartezeit mitten im Countdown aenderte, wartete bis
    ///    zum naechsten Neustart weiter nach dem alten Wert. Jetzt gilt die Eingabe binnen
    ///    einer Sekunde.
    /// </summary>
    private void StartMonitoringDelayed()
    {
        _startupDelayStartTick = Environment.TickCount64;
        _startupDelayTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _startupDelayTimer.Tick += (_, _) =>
        {
            if (_disposed)
            {
                CancelStartupDelay();
                return;
            }
            var elapsed = ElapsedStartupDelay();
            var network = System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();
            if (StartupDelay.ReadyToStart(elapsed, CurrentStartupDelay(), network))
            {
                CancelStartupDelay();
                ConnectorMonitor.Restart();
                UpdateTrayStatus();
                return;
            }
            ShowStartupDelayTray(elapsed);
        };
        _startupDelayTimer.Start();
        ShowStartupDelayTray(TimeSpan.Zero);
    }

    /// <summary>Die gerade geltende Wartezeit, je nach Startart und Einstellungen.</summary>
    private TimeSpan CurrentStartupDelay() =>
        StartupDelay.For(App.StartedInTray, _settings.AutostartDelaySeconds);

    /// <summary>Verstrichene Zeit seit Beginn der Wartezeit – monotonisch, unabhaengig von der Uhrzeit.</summary>
    private TimeSpan ElapsedStartupDelay() =>
        StartupDelay.ElapsedSince(_startupDelayStartTick, Environment.TickCount64);

    /// <summary>
    /// Einstellungen wurden gespeichert: laeuft gerade die Wartezeit, richtet sie sich neu aus.
    /// Bei 0 Sekunden geht es ohne naechsten Takt sofort los – sonst gilt die neue Vorgabe
    /// spaetestens nach einer Sekunde, weil der Takt die Wartezeit ohnehin jedes Mal neu liest.
    /// </summary>
    private void RefreshStartupDelay()
    {
        if (_startupDelayTimer is null)
            return;

        if (StartupDelay.ShouldStartRightAway(App.StartedInTray, _settings.AutostartDelaySeconds))
        {
            CancelStartupDelay();
            ConnectorMonitor.Restart();
            UpdateTrayStatus();
            return;
        }

        ShowStartupDelayTray(ElapsedStartupDelay());
    }

    /// <summary>Tray-Hinweis fuer die laufende Wartezeit: Countdown oder Netzwerkwaiting.</summary>
    private void ShowStartupDelayTray(TimeSpan elapsed)
    {
        var remaining = CurrentStartupDelay() - elapsed;
        SetTrayStatus(_trayIconNeutral, remaining > TimeSpan.Zero
            ? LocalizationService.Pick($"TI-Monitor – Überwachung startet in {Math.Ceiling(remaining.TotalSeconds)} s",
                $"TI-Monitor – monitoring starts in {Math.Ceiling(remaining.TotalSeconds)} s")
            : LocalizationService.Pick("TI-Monitor – wartet auf Netzwerk …", "TI-Monitor – waiting for network …"));
    }

    /// <summary>Wartezeit beenden (Start, "Jetzt abfragen", neue Einstellungen, Beenden).</summary>
    private void CancelStartupDelay()
    {
        _startupDelayTimer?.Stop();
        _startupDelayTimer = null;
    }

    /// <summary>Nach Änderung der Konnektor-Einstellungen: Überwachung neu starten.</summary>
    public void ApplyConnectorSettings()
    {
        CancelStartupDelay();
        ConnectorMonitor.Restart();
        UpdateTrayStatus();
        _settingsWindow?.SyncFrom(_settings);
    }

    private void RefreshConnectorNow()
    {
        CancelStartupDelay();
        ConnectorMonitor.PollNow();
        UpdateTrayStatus();
    }

    public void OpenConnectorWindow()
    {
        if (_disposed)
            return;

        if (_connectorWindow is not null)
        {
            if (!_connectorWindow.IsVisible)
                _connectorWindow.Show();
            if (_connectorWindow.WindowState == WindowState.Minimized)
                _connectorWindow.WindowState = WindowState.Normal;
            _connectorWindow.Activate();
            return;
        }

        _connectorWindow = new ConnectorWindow(this);
        _connectorWindow.Closed += (_, _) => _connectorWindow = null;
        _connectorWindow.Show();
        _connectorWindow.Activate();
    }

    /// <summary>Tray-Symbol und Tooltip aus dem letzten Stand der Ueberwachung.</summary>
    private void UpdateTrayStatus()
    {
        if (_disposed)
            return;

        var monitor = ConnectorMonitor;
        var state = ConnectorTrayState.Classify(_settings.Connector, monitor.LastSnapshot is not null,
            monitor.LastError is not null, monitor.LastErrorIsConfiguration);

        Drawing.Icon icon;
        string text;
        switch (state)
        {
            case ConnectorTrayState.State.NotSetUp:
                icon = _trayIconNeutral;
                text = LocalizationService.Pick("Konnektor nicht eingerichtet", "Connector not set up");
                break;
            case ConnectorTrayState.State.MonitoringOff:
                icon = _trayIconNeutral;
                text = LocalizationService.Pick("Überwachung aus", "Monitoring off");
                break;
            case ConnectorTrayState.State.Querying:
                icon = _trayIconNeutral;
                text = LocalizationService.Pick("Konnektor wird abgefragt …", "Querying connector …");
                break;
            case ConnectorTrayState.State.Unreachable:
                icon = _trayIconError;
                text = LocalizationService.Pick("Konnektor nicht erreichbar", "Connector unreachable");
                break;
            case ConnectorTrayState.State.Rejected:
                icon = _trayIconWarning;
                text = LocalizationService.Pick("Konnektor lehnt Abfrage ab", "Connector rejects request");
                break;
            default:
            {
                var worst = ConnectorHealth.Worst(monitor.LastAlerts);
                icon = worst switch
                {
                    ToastUrgency.Error => _trayIconError,
                    ToastUrgency.Warning => _trayIconWarning,
                    _ => _trayIconOk
                };
                text = monitor.LastAlerts.Count switch
                {
                    0 => LocalizationService.Pick($"Konnektor OK · {monitor.LastSnapshot!.RetrievedAt:HH:mm}",
                        $"Connector OK · {monitor.LastSnapshot!.RetrievedAt:HH:mm}"),
                    1 => monitor.LastAlerts[0].Title,
                    var n => LocalizationService.Pick($"{n} Hinweise am Konnektor", $"{n} connector notices")
                };
                break;
            }
        }

        SetTrayStatus(icon, "TI-Monitor – " + text);
    }

    private void SetTrayStatus(Drawing.Icon icon, string text)
    {
        _tray.Icon = icon;
        // NotifyIcon.Text ist auf 127 Zeichen begrenzt (aeltere Windows-Versionen: 63).
        _tray.Text = text.Length > 63 ? text[..62] + "…" : text;
    }

    private void DisposeConnector()
    {
        CancelStartupDelay();
        try { _connectorMonitor?.Dispose(); } catch { /* ignore */ }
        try { _connectorWindow?.Close(); } catch { /* ignore */ }
    }
}
