using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace TIMonitor;

/// <summary>
/// Unsichtbarer Tray-Host der App. Er besitzt das Tray-Symbol, die Konnektor-Ueberwachung,
/// die Update-Pruefung und die Einstellungen. Sichtbar wird nur das Konnektor-Fenster (Klick
/// aufs Tray-Symbol), die Einstellungen und "Über".
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Wie oft im Hintergrund nach einer neuen Version gesucht wird.</summary>
    private static readonly TimeSpan UpdateCheckInterval = TimeSpan.FromHours(6);

    /// <summary>Erste Update-Pruefung kurz nach dem Start – der Konnektor-Abruf hat Vorrang.</summary>
    private static readonly TimeSpan FirstUpdateCheckDelay = TimeSpan.FromSeconds(45);

    private readonly Forms.NotifyIcon _tray;
    private readonly System.Windows.Threading.DispatcherTimer _updateTimer;

    private AppSettings _settings;
    private bool _disposed;

    private EventWaitHandle? _showWindowEvent;
    private CancellationTokenSource? _showWindowCts;
    private Forms.ToolStripMenuItem? _autostartMenuItem;
    private Forms.ToolStripMenuItem? _notificationsMenuItem;
    private Forms.ToolStripMenuItem? _installUpdateMenuItem;
    private SettingsWindow? _settingsWindow;

    public MainWindow()
    {
        // Nie sichtbar: nur Dispatcher-Anker und Besitzer der Tray-Ressourcen.
        Width = 0;
        Height = 0;
        WindowStyle = WindowStyle.None;
        ShowInTaskbar = false;
        ShowActivated = false;
        Visibility = Visibility.Hidden;

        _settings = App.InitialSettings ?? SettingsStore.Load();
        ToastService.SetNotificationsEnabledProvider(() => _settings.NotificationsEnabled);

        CreateTrayIcons();
        _tray = new Forms.NotifyIcon
        {
            Visible = true,
            Text = "TI-Monitor",
            Icon = _trayIconNeutral
        };
        ToastService.SetFallbackTray(_tray);

        _tray.MouseClick += (_, e) =>
        {
            if (e.Button == Forms.MouseButtons.Left)
                OpenConnectorWindow();
        };
        // Fallback: Klick auf Balloon (wenn Toast-API fehlschlägt) öffnet das Fenster.
        _tray.BalloonTipClicked += (_, _) =>
            Dispatcher.Invoke(() => HandleToastActivation(ToastService.LastFocusKey));

        _tray.ContextMenuStrip = BuildMenu();

        StartShowWindowListener();

        _updateTimer = new System.Windows.Threading.DispatcherTimer { Interval = FirstUpdateCheckDelay };
        _updateTimer.Tick += async (_, _) =>
        {
            _updateTimer.Interval = UpdateCheckInterval;
            await CheckForUpdatesSafeAsync();
        };

        InitializeConnector();
        _updateTimer.Start();

        if (SettingsStore.SaveBlocked)
            StartSettingsRecovery();
    }

    /// <summary>
    /// settings.json war beim Start gesperrt: Hinweis zeigen und im Hintergrund erneut lesen.
    /// Gelingt das, uebernimmt die App die echten Einstellungen (Konnektor-Zugang, Autostart …).
    /// </summary>
    private void StartSettingsRecovery()
    {
        ToastService.Show(
            LocalizationService.Pick("Einstellungen nicht lesbar", "Settings unreadable"),
            LocalizationService.Pick("settings.json ist gerade gesperrt (z. B. Virenscanner). Die App versucht es weiter und speichert so lange nichts, damit nichts überschrieben wird.",
                "settings.json is currently locked (e.g. by a virus scanner). The app keeps retrying and saves nothing meanwhile so nothing gets overwritten."),
            ToastUrgency.Warning);
        var retry = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        retry.Tick += (_, _) =>
        {
            if (_disposed)
            {
                retry.Stop();
                return;
            }
            var loaded = SettingsStore.Load();
            if (SettingsStore.SaveBlocked)
                return;
            retry.Stop();
            LocalizationService.Configure(loaded.Language);
            ThemeService.ApplyTheme(loaded.DarkMode);
            AutostartService.SetEnabled(loaded.AutoStart);
            ApplySettings(loaded, themeChanged: true);
            ApplyConnectorSettings();
            ToastService.Show(
                LocalizationService.Pick("Einstellungen wieder geladen", "Settings loaded again"),
                LocalizationService.Pick("settings.json ist wieder lesbar – die gespeicherten Einstellungen gelten.", "settings.json is readable again – your saved settings apply."),
                ToastUrgency.Info);
        };
        retry.Start();
    }

    // =============================================================
    // TRAY-MENÜ
    // =============================================================

    private Forms.ContextMenuStrip BuildMenu()
    {
        var menu = new Forms.ContextMenuStrip();

        var open = new Forms.ToolStripMenuItem(LocalizationService.Pick("Konnektor anzeigen", "Show connector"), MenuIcon("\uE968"),
            (_, _) => Dispatcher.Invoke(OpenConnectorWindow));
        open.Font = new Drawing.Font(open.Font, Drawing.FontStyle.Bold);
        menu.Items.Add(open);
        menu.Items.Add(LocalizationService.Pick("Jetzt abfragen", "Query now"), MenuIcon("\uE72C"), (_, _) => Dispatcher.Invoke(RefreshConnectorNow));

        menu.Items.Add(new Forms.ToolStripSeparator());

        _installUpdateMenuItem = new Forms.ToolStripMenuItem(LocalizationService.Translate("Update installieren"), MenuIcon("\uE896"))
        {
            Visible = false
        };
        _installUpdateMenuItem.Click += (_, _) => Dispatcher.Invoke(() => _ = InstallAvailableUpdateAsync());
        menu.Items.Add(_installUpdateMenuItem);
        menu.Items.Add(LocalizationService.Translate("Updates prüfen"), MenuIcon("\uE9D5"),
            (_, _) => Dispatcher.Invoke(() => _ = CheckForUpdatesAsync(userInitiated: true)));
        menu.Items.Add(LocalizationService.Translate("Einstellungen…"), MenuIcon("\uE713"), (_, _) => Dispatcher.Invoke(OpenSettingsWindow));
        menu.Items.Add(LocalizationService.Translate("Über TI-Monitor…"), MenuIcon("\uE946"), (_, _) => Dispatcher.Invoke(ShowAbout));

        menu.Items.Add(new Forms.ToolStripSeparator());

        _autostartMenuItem = new Forms.ToolStripMenuItem(LocalizationService.Translate("Autostart: aus"), MenuIcon("\uE7E8"));
        _autostartMenuItem.Click += (_, _) => ToggleAutostartFromMenu();
        SyncAutostartMenuItem();
        menu.Items.Add(_autostartMenuItem);

        _notificationsMenuItem = new Forms.ToolStripMenuItem(LocalizationService.Translate("Benachrichtigungen: an"), MenuIcon("\uEA8F"));
        _notificationsMenuItem.Click += (_, _) => ToggleNotificationsFromMenu();
        SyncNotificationsMenuItem();
        menu.Items.Add(_notificationsMenuItem);

        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(LocalizationService.Translate("Beenden"), MenuIcon("\uF3B1"), (_, _) => Dispatcher.Invoke(CloseApp));
        return menu;
    }

    /// <summary>Linien-Symbol fuers Tray-Menü (dunkles Schiefergrau auf hellem Menü).</summary>
    private static Drawing.Image? MenuIcon(string glyph) =>
        AppIcon.RenderBitmap(glyph, 32, System.Windows.Media.Color.FromRgb(51, 65, 85));

    private void ToggleAutostartFromMenu()
    {
        _settings.AutoStart = !_settings.AutoStart;
        SettingsStore.Save(_settings);
        AutostartService.SetEnabled(_settings.AutoStart);
        SyncAutostartMenuItem();
        _settingsWindow?.SyncFrom(_settings);
    }

    private void SyncAutostartMenuItem()
    {
        if (_autostartMenuItem is null)
            return;
        var on = _settings.AutoStart;
        _autostartMenuItem.Checked = on;
        _autostartMenuItem.Text = LocalizationService.Translate(on ? "Autostart: an" : "Autostart: aus");
    }

    private void ToggleNotificationsFromMenu()
    {
        _settings.NotificationsEnabled = !_settings.NotificationsEnabled;
        SettingsStore.Save(_settings);
        SyncNotificationsMenuItem();
        _settingsWindow?.SyncFrom(_settings);
    }

    private void SyncNotificationsMenuItem()
    {
        if (_notificationsMenuItem is null)
            return;
        var on = _settings.NotificationsEnabled;
        _notificationsMenuItem.Checked = on;
        _notificationsMenuItem.Text = LocalizationService.Translate(on ? "Benachrichtigungen: an" : "Benachrichtigungen: aus");
    }

    // =============================================================
    // SHOW-WINDOW EVENT (zweite Instanz)
    // =============================================================

    private void StartShowWindowListener()
    {
        try
        {
            // Das Event hat App vor der Mutex-Pruefung angelegt (startsicher fuer Instanz 2).
            _showWindowEvent = OpenOrCreateShowWindowEvent(App.ShowWindowEventName);
            _showWindowCts = new CancellationTokenSource();
            var token = _showWindowCts.Token;

            _ = Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (_showWindowEvent.WaitOne(500) && !_disposed)
                            Dispatcher.Invoke(OpenConnectorWindow);
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    catch
                    {
                        Thread.Sleep(200);
                    }
                }
            }, token);
        }
        catch
        {
            // optional
        }
    }

    private static EventWaitHandle OpenOrCreateShowWindowEvent(string name)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            try
            {
                return EventWaitHandle.OpenExisting(name);
            }
            catch
            {
                Thread.Sleep(40);
            }
        }

        return new EventWaitHandle(false, EventResetMode.AutoReset, name);
    }

    private void StopShowWindowListener()
    {
        try
        {
            _showWindowCts?.Cancel();
            _showWindowCts?.Dispose();
            _showWindowCts = null;
            _showWindowEvent?.Dispose();
            _showWindowEvent = null;
        }
        catch
        {
            // ignore
        }
    }

    // =============================================================
    // EINSTELLUNGEN
    // =============================================================

    public AppSettings GetSettingsSnapshot() => _settings;

    /// <summary>
    /// Im Konnektor-Fenster weggeklickte Hinweise (Titel + Kernsatz). Gilt bis zum Beenden der
    /// App; aendert sich der Text, erscheint der Hinweis wieder.
    /// </summary>
    public HashSet<string> DismissedNotices { get; } = new(StringComparer.Ordinal);

    public void ApplySettings(AppSettings settings, bool themeChanged = false)
    {
        _settings = settings;
        SyncAutostartMenuItem();
        SyncNotificationsMenuItem();
        // Laeuft gerade die Autostart-Wartezeit, gilt die neue Sekundenzahl ab sofort –
        // sonst wirke eine Eingabe erst beim naechsten Neustart.
        RefreshStartupDelay();
        if (themeChanged)
            _connectorWindow?.ApplyThemeRefresh();
        _settingsWindow?.SyncFrom(_settings);
    }

    /// <summary>Toast-Klick: SMC-B-Erinnerung führt zur Karte, alles andere zum Konnektor-Fenster.</summary>
    public void HandleToastActivation(string? focusKey)
    {
        OpenConnectorWindow();
        if (ConnectorSmcbReminder.TryParseFocus(focusKey, out var cardId))
            _ = _connectorWindow?.ShowSmcbAsync(cardId);
    }

    public void OpenSettingsWindow()
    {
        if (_settingsWindow is not null)
        {
            if (!_settingsWindow.IsVisible)
                _settingsWindow.Show();
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(this);
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
    }

    private void ShowAbout()
    {
        var about = new AboutWindow { ShowInTaskbar = true };
        about.ShowDialog();
    }

    // =============================================================
    // VERSION
    // =============================================================

    public static string GetDisplayVersion()
    {
        var asm = Assembly.GetExecutingAssembly();
        var informational = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
            return NormalizeDisplayVersion(informational);

        try
        {
            var path = asm.Location;
            if (!string.IsNullOrEmpty(path))
            {
                var fvi = FileVersionInfo.GetVersionInfo(path);
                if (!string.IsNullOrWhiteSpace(fvi.ProductVersion))
                    return NormalizeDisplayVersion(fvi.ProductVersion);
                if (!string.IsNullOrWhiteSpace(fvi.FileVersion))
                    return NormalizeDisplayVersion(fvi.FileVersion!);
            }
        }
        catch
        {
            // fall through
        }

        return "1.0.0";
    }

    private static string NormalizeDisplayVersion(string value)
    {
        var version = value.Split('+')[0].Trim();
        if (version.Length > 0 && (version[0] == 'v' || version[0] == 'V'))
            version = version[1..].Trim();
        return string.IsNullOrWhiteSpace(version) ? "1.0.0" : version;
    }

    // =============================================================
    // BEENDEN / NEUSTART
    // =============================================================

    public void Dispose() => DisposeRuntime();

    /// <summary>Idempotentes Aufraeumen fuer CloseApp und App.OnExit.</summary>
    private void DisposeRuntime()
    {
        if (_disposed)
            return;
        _disposed = true;

        try { _updateTimer.Stop(); } catch { /* ignore */ }
        StopShowWindowListener();
        DisposeConnector();
        try { _settingsWindow?.Close(); } catch { /* ignore */ }

        try
        {
            _tray.Visible = false;
            _tray.Dispose();
        }
        catch
        {
            // already disposed
        }

        DisposeTrayIcons();
    }

    /// <summary>
    /// Startet eine neue Instanz und beendet diese (z. B. nach einem Sprachwechsel). Gibt den
    /// Single-Instance-Mutex vorher frei, sonst haelt sich die neue Instanz fuer ein Duplikat.
    /// </summary>
    public bool RestartApplication()
    {
        try
        {
            var executablePath = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
                return false;

            if (System.Windows.Application.Current is App app)
                app.ReleaseSingleInstanceForRestart();

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = Path.GetDirectoryName(executablePath) ?? AppContext.BaseDirectory,
                    UseShellExecute = true
                });
            }
            catch
            {
                return false;
            }

            CloseApp();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void CloseApp()
    {
        DisposeRuntime();
        System.Windows.Application.Current.Shutdown();
    }
}
