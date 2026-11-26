using System.Windows;

namespace TIMonitor;

public partial class SettingsWindow : Window
{
    private readonly MainWindow _ownerMain;
    private bool _initializing;
    private AppSettings _settings;


    public SettingsWindow(MainWindow owner)
    {
        InitializeComponent();
        LocalizationService.Apply(this);
        // Die Tray-Host-Fensterinstanz ist nie sichtbar – eigenes Taskleistensymbol.
        Owner = owner.IsVisible ? owner : null;
        ShowInTaskbar = true;
        _ownerMain = owner;
        _settings = owner.GetSettingsSnapshot();

        _initializing = true;
        DarkModeToggle.IsChecked = _settings.DarkMode;
        AutoStartToggle.IsChecked = _settings.AutoStart;
        AutostartDelayBox.Text = _settings.AutostartDelaySeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
        AutoInstallUpdatesToggle.IsChecked = _settings.AutoInstallUpdates;
        NotificationsMasterToggle.IsChecked = _settings.NotificationsEnabled;
        SetLanguageSelection(_settings.Language);
        LoadConnectorToggles();
        _initializing = false;
    }

    /// <summary>Refresh toggles if MainWindow changed settings externally (e.g. tray Autostart).</summary>
    public void SyncFrom(AppSettings settings)
    {
        _settings = settings;
        _initializing = true;
        DarkModeToggle.IsChecked = settings.DarkMode;
        AutoStartToggle.IsChecked = settings.AutoStart;
        AutostartDelayBox.Text = settings.AutostartDelaySeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
        AutoInstallUpdatesToggle.IsChecked = settings.AutoInstallUpdates;
        NotificationsMasterToggle.IsChecked = settings.NotificationsEnabled;
        SetLanguageSelection(settings.Language);
        LoadConnectorToggles();
        _initializing = false;
    }


    private void NotificationsMaster_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        _settings.NotificationsEnabled = NotificationsMasterToggle.IsChecked == true;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
    }


    private void DarkModeToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var dark = DarkModeToggle.IsChecked == true;
        ThemeService.ApplyTheme(dark);
        _settings.DarkMode = dark;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings, themeChanged: true);
    }

    private void AutostartDelay_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        var before = _settings.AutostartDelaySeconds;
        if (int.TryParse(AutostartDelayBox.Text.Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var seconds))
            _settings.AutostartDelaySeconds = Math.Clamp(seconds, 0, StartupDelay.MaxSeconds);
        AutostartDelayBox.Text = _settings.AutostartDelaySeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (before == _settings.AutostartDelaySeconds)
            return;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
    }

    private void AutoStartToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var enabled = AutoStartToggle.IsChecked == true;
        _settings.AutoStart = enabled;
        SettingsStore.Save(_settings);
        AutostartService.SetEnabled(enabled);
        _ownerMain.ApplySettings(_settings);
    }

    private void AutoInstallUpdatesToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        _settings.AutoInstallUpdates = AutoInstallUpdatesToggle.IsChecked == true;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
    }

    private void SetLanguageSelection(string? language)
    {
        var mode = language?.Trim().ToLowerInvariant();
        LanguageGermanToggle.IsChecked = mode == "de";
        LanguageEnglishToggle.IsChecked = mode == "en";
        LanguageSystemToggle.IsChecked = mode is not "de" and not "en";
    }

    private void Language_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        _settings.Language = LanguageGermanToggle.IsChecked == true
            ? "de"
            : LanguageEnglishToggle.IsChecked == true
                ? "en"
                : "system";

        SettingsStore.Save(_settings);
        LanguageRestartHint.Text = LocalizationService.Translate(
            "Die Auswahl wurde gespeichert und wird nach einem Neustart der App übernommen.");
        RestartForLanguageButton.Visibility = Visibility.Visible;
    }

    private void RestartForLanguage_Click(object sender, RoutedEventArgs e)
    {
        if (!_ownerMain.RestartApplication())
        {
            System.Windows.MessageBox.Show(
                LocalizationService.Translate("Die App konnte nicht neu gestartet werden. Bitte schließen und öffnen Sie sie manuell."),
                LocalizationService.Translate("Neustart nicht möglich"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private async void CheckForUpdates_Click(object sender, RoutedEventArgs e)
    {
        CheckForUpdatesButton.IsEnabled = false;
        UpdateStatusText.Text = LocalizationService.Translate("Prüfe auf neue Version …");

        try
        {
            var result = await _ownerMain.CheckForUpdatesAsync(userInitiated: true);
            UpdateStatusText.Text = result.IsSuccess
                ? result.IsUpdateAvailable
                    ? LocalizationService.IsGerman ? $"Update {result.LatestVersion} verfügbar." : $"Update {result.LatestVersion} available."
                    : LocalizationService.IsGerman ? $"Aktuell: Version {result.CurrentVersion}." : $"Current: version {result.CurrentVersion}."
                : LocalizationService.TranslateMessage(result.ErrorMessage ?? "Update-Prüfung fehlgeschlagen.");
        }
        catch (Exception ex)
        {
            App.LogUnhandled("SettingsUpdateCheck", ex);
            var message = LocalizationService.TranslateMessage($"Update-Prüfung fehlgeschlagen: {ex.Message}");
            UpdateStatusText.Text = message;
            System.Windows.MessageBox.Show(
                message,
                LocalizationService.Translate("Updates prüfen"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        finally
        {
            CheckForUpdatesButton.IsEnabled = true;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void LoadConnectorToggles()
    {
        var c = _settings.Connector;
        ConnectorEnabledToggle.IsChecked = c.Enabled;
        ConnectorMonitoringToggle.IsChecked = c.MonitoringEnabled;
        ConnectorEventsToggle.IsChecked = c.EventSubscriptionsEnabled;
        ConnectorHistoryToggle.IsChecked = c.HistoryEnabled;
        ConnectorPollBox.Text = c.PollMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture);
        ConnectorWarnBox.Text = c.CertificateWarningDays.ToString(System.Globalization.CultureInfo.InvariantCulture);
        ConnectorCertExpiryToggle.IsChecked = c.NotifyCertificateExpiry;
        ConnectorPinStatusToggle.IsChecked = c.NotifyPinStatus;
        ToastCardRemovedToggle.IsChecked = c.ToastCardRemoved;
        ToastCardInsertedToggle.IsChecked = c.ToastCardInserted;
        ToastTerminalDisconnectedToggle.IsChecked = c.ToastTerminalDisconnected;
        ToastTerminalConnectedToggle.IsChecked = c.ToastTerminalConnected;
        ToastForSmcBToggle.IsChecked = c.ToastForSmcB;
        ToastForHbaToggle.IsChecked = c.ToastForHba;
    }

    /// <summary>
    /// Benachrichtigungsfilter speichern. Kein Neustart des Monitors noetig – er liest die
    /// Einstellungen bei jedem Ereignis und Abruf neu, und ein Neustart wuerde die Abos kappen.
    /// </summary>
    private void ConnectorNotify_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        var c = _settings.Connector;
        c.NotifyCertificateExpiry = ConnectorCertExpiryToggle.IsChecked == true;
        c.NotifyPinStatus = ConnectorPinStatusToggle.IsChecked == true;
        c.ToastCardRemoved = ToastCardRemovedToggle.IsChecked == true;
        c.ToastCardInserted = ToastCardInsertedToggle.IsChecked == true;
        c.ToastTerminalDisconnected = ToastTerminalDisconnectedToggle.IsChecked == true;
        c.ToastTerminalConnected = ToastTerminalConnectedToggle.IsChecked == true;
        c.ToastForSmcB = ToastForSmcBToggle.IsChecked == true;
        c.ToastForHba = ToastForHbaToggle.IsChecked == true;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
    }

    private void ConnectorSetting_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        _settings.Connector.Enabled = ConnectorEnabledToggle.IsChecked == true;
        _settings.Connector.MonitoringEnabled = ConnectorMonitoringToggle.IsChecked == true;
        _settings.Connector.EventSubscriptionsEnabled = ConnectorEventsToggle.IsChecked == true;
        _settings.Connector.HistoryEnabled = ConnectorHistoryToggle.IsChecked == true;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
        _ownerMain.ApplyConnectorSettings();
    }



    private void ConnectorPoll_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;
        var beforePoll = _settings.Connector.PollMinutes;
        var beforeDays = _settings.Connector.CertificateWarningDays;
        if (int.TryParse(ConnectorPollBox.Text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var poll))
            _settings.Connector.PollMinutes = Math.Clamp(poll, 1, 120);
        if (int.TryParse(ConnectorWarnBox.Text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var days))
            _settings.Connector.CertificateWarningDays = Math.Clamp(days, 1, 365);
        ConnectorPollBox.Text = _settings.Connector.PollMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture);
        ConnectorWarnBox.Text = _settings.Connector.CertificateWarningDays.ToString(System.Globalization.CultureInfo.InvariantCulture);
        // Nur Fokuswechsel ohne Aenderung: nichts speichern, nichts neu starten.
        if (beforePoll == _settings.Connector.PollMinutes && beforeDays == _settings.Connector.CertificateWarningDays)
            return;
        SettingsStore.Save(_settings);
        _ownerMain.ApplySettings(_settings);
        _ownerMain.ApplyConnectorSettings();
    }

    private void OpenConnector_Click(object sender, RoutedEventArgs e) => _ownerMain.OpenConnectorWindow();
}
