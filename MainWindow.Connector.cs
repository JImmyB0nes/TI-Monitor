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

    private void InitializeConnector()
    {
        var delay = StartupDelay.For(App.StartedInTray, _settings.AutostartDelaySeconds);
        if (delay > TimeSpan.Zero && ConnectorTrayState.IsSetUp(_settings.Connector))
            StartMonitoringDelayed(delay);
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
    /// </summary>
    private void StartMonitoringDelayed(TimeSpan delay)
    {
        var started = DateTime.Now;
        _startupDelayTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _startupDelayTimer.Tick += (_, _) =>
        {
            if (_disposed)
            {
                CancelStartupDelay();
                return;
            }
            var elapsed = DateTime.Now - started;
            var network = System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();
            if (StartupDelay.ReadyToStart(elapsed, delay, network))
            {
                CancelStartupDelay();
                ConnectorMonitor.Restart();
                UpdateTrayStatus();
                return;
            }
            var remaining = delay - elapsed;
            SetTrayStatus(_trayIconNeutral, remaining > TimeSpan.Zero
                ? LocalizationService.Pick($"TI-Monitor – Überwachung startet in {Math.Ceiling(remaining.TotalSeconds)} s",
                    $"TI-Monitor – monitoring starts in {Math.Ceiling(remaining.TotalSeconds)} s")
                : LocalizationService.Pick("TI-Monitor – wartet auf Netzwerk …", "TI-Monitor – waiting for network …"));
        };
        _startupDelayTimer.Start();
        SetTrayStatus(_trayIconNeutral, LocalizationService.Pick($"TI-Monitor – Überwachung startet in {Math.Ceiling(delay.TotalSeconds)} s",
            $"TI-Monitor – monitoring starts in {Math.Ceiling(delay.TotalSeconds)} s"));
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
