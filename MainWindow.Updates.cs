using System.Windows;

namespace TIMonitor;

/// <summary>Update-Pruefung, Hinweise per Toast und Installation aus dem Tray-Menü.</summary>
public partial class MainWindow
{
    private string? _availableUpdateDownloadUrl;
    private string? _availableUpdateChecksumUrl;
    private string? _lastNotifiedUpdateVersion;
    private readonly SemaphoreSlim _updateCheckGate = new(1, 1);
    private readonly SemaphoreSlim _updateInstallGate = new(1, 1);

    private async Task CheckForUpdatesSafeAsync()
    {
        try
        {
            await CheckForUpdatesAsync(userInitiated: false);
        }
        catch (Exception ex)
        {
            App.LogUnhandled("BackgroundUpdateCheck", ex);
        }
    }

    public async Task<UpdateCheckResult> CheckForUpdatesAsync(bool userInitiated)
    {
        await _updateCheckGate.WaitAsync();
        try
        {
            var result = await UpdateService.CheckAsync();

            if (!result.IsSuccess)
            {
                if (userInitiated)
                    ShowMessage(LocalizationService.TranslateMessage(result.ErrorMessage ?? "Die Update-Prüfung ist fehlgeschlagen."),
                        "Updates prüfen", MessageBoxImage.Warning);
                return result;
            }

            if (!result.IsUpdateAvailable)
            {
                SetAvailableUpdate(null);
                ClearAutomaticUpdateRetry();
                if (userInitiated)
                    ShowMessage(LocalizationService.IsGerman
                            ? $"TI-Monitor ist aktuell (Version {result.CurrentVersion})."
                            : $"TI-Monitor is up to date (version {result.CurrentVersion}).",
                        "Updates prüfen", MessageBoxImage.Information);
                return result;
            }

            var message =
                $"{LocalizationService.Translate("Version")} {result.LatestVersion} {LocalizationService.Translate("ist verfügbar. Aktuell installiert:")} {result.CurrentVersion}.";

            // Ein Release kann sichtbar sein, bevor Setup.exe und checksums.txt hochgeladen sind.
            // Dann nur informieren – nie eine Release-Seite als "Installer" anbieten.
            if (string.IsNullOrWhiteSpace(result.DownloadUrl))
            {
                SetAvailableUpdate(null);
                if (userInitiated)
                    ShowMessage($"{message}\n\n{LocalizationService.Translate("Der Installer wird gerade noch erstellt. Bitte in wenigen Minuten erneut prüfen.")}",
                        "Update wird vorbereitet", MessageBoxImage.Information);
                return result;
            }

            SetAvailableUpdate(result);

            if (!userInitiated)
            {
                if (_settings.AutoInstallUpdates &&
                    AutoUpdateRetryPolicy.ShouldAttempt(
                        result.LatestVersion,
                        _settings.LastAutoInstallFailureVersion,
                        _settings.AutoInstallRetryAfterUtc ?? DateTime.MinValue,
                        DateTime.UtcNow))
                {
                    var automatic = await DownloadAndLaunchSerializedAsync(result.DownloadUrl!, result.ChecksumUrl,
                        silent: true, updateVersion: result.LatestVersion);
                    if (automatic.IsSuccess)
                    {
                        CloseApp();
                        return result;
                    }

                    _settings.LastAutoInstallFailureVersion = result.LatestVersion;
                    _settings.AutoInstallRetryAfterUtc = AutoUpdateRetryPolicy.GetNextRetryUtc(DateTime.UtcNow);
                    SettingsStore.Save(_settings);
                    ToastService.Show(
                        LocalizationService.Translate("Automatisches Update fehlgeschlagen"),
                        $"{LocalizationService.TranslateMessage(automatic.Message)}\n{LocalizationService.Translate("Nächster Versuch frühestens in 6 Stunden.")}",
                        ToastUrgency.Warning);
                }

                NotifyUpdateAvailable(result, message);
                return result;
            }

            var answer = System.Windows.MessageBox.Show(
                $"{message}\n\n{LocalizationService.Translate("Jetzt den Setup-Installer herunterladen und starten?")}",
                LocalizationService.Translate("Update verfügbar"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);
            if (answer == MessageBoxResult.Yes)
                await InstallAvailableUpdateAsync();

            return result;
        }
        finally
        {
            _updateCheckGate.Release();
        }
    }

    /// <summary>Tray-Menüpunkt "Update installieren" (und Ja im Update-Dialog).</summary>
    private async Task InstallAvailableUpdateAsync()
    {
        if (string.IsNullOrWhiteSpace(_availableUpdateDownloadUrl))
            return;

        if (_installUpdateMenuItem is not null)
            _installUpdateMenuItem.Enabled = false;

        UpdateDownloadResult download;
        try
        {
            download = await DownloadAndLaunchSerializedAsync(_availableUpdateDownloadUrl, _availableUpdateChecksumUrl);
        }
        catch (Exception ex)
        {
            App.LogUnhandled("InstallUpdate", ex);
            download = new UpdateDownloadResult(false, $"Download oder Start fehlgeschlagen: {ex.Message}");
        }
        finally
        {
            if (_installUpdateMenuItem is not null)
                _installUpdateMenuItem.Enabled = true;
        }

        if (download.IsSuccess)
        {
            // Das Setup schliesst die laufende App selbst (Inno: CloseApplications).
            ToastService.Show(LocalizationService.Translate("Update"), LocalizationService.TranslateMessage(download.Message), ToastUrgency.Info);
            return;
        }

        ShowMessage(LocalizationService.TranslateMessage(download.Message), "Update", MessageBoxImage.Warning);
    }

    private void SetAvailableUpdate(UpdateCheckResult? result)
    {
        _availableUpdateDownloadUrl = result?.DownloadUrl;
        _availableUpdateChecksumUrl = result?.ChecksumUrl;
        if (_installUpdateMenuItem is null)
            return;
        _installUpdateMenuItem.Visible = result is not null;
        if (result is not null)
            _installUpdateMenuItem.Text = LocalizationService.IsGerman
                ? $"Update {result.LatestVersion} installieren"
                : $"Install update {result.LatestVersion}";
    }

    private async Task<UpdateDownloadResult> DownloadAndLaunchSerializedAsync(
        string downloadUrl,
        string? checksumUrl,
        bool silent = false,
        string? updateVersion = null)
    {
        await _updateInstallGate.WaitAsync();
        try
        {
            return await UpdateService.DownloadAndLaunchAsync(downloadUrl, checksumUrl, silent, updateVersion);
        }
        finally
        {
            _updateInstallGate.Release();
        }
    }

    private void ClearAutomaticUpdateRetry()
    {
        if (_settings.LastAutoInstallFailureVersion is null && _settings.AutoInstallRetryAfterUtc is null)
            return;

        _settings.LastAutoInstallFailureVersion = null;
        _settings.AutoInstallRetryAfterUtc = null;
        SettingsStore.Save(_settings);
    }

    public void ShowUpdateFailureAfterRestart() =>
        ShowMessage(LocalizationService.Translate("Das automatische Update konnte nicht abgeschlossen werden. Die bisherige Version wurde wieder gestartet. Details stehen in %AppData%\\TIMonitor\\update-install.log."),
            "Update fehlgeschlagen", MessageBoxImage.Warning);

    /// <summary>Einmal je Version per Toast; danach bleibt der Menüpunkt im Tray.</summary>
    private void NotifyUpdateAvailable(UpdateCheckResult result, string message)
    {
        var latest = result.LatestVersion ?? string.Empty;
        if (string.Equals(_lastNotifiedUpdateVersion, latest, StringComparison.OrdinalIgnoreCase))
            return;

        _lastNotifiedUpdateVersion = latest;
        ToastService.Show(
            LocalizationService.Translate("Update verfügbar"),
            $"{message} {LocalizationService.Pick("Installieren über das Tray-Menü.", "Install it from the tray menu.")}",
            ToastUrgency.Info);
    }

    private static void ShowMessage(string text, string titleKey, MessageBoxImage image) =>
        System.Windows.MessageBox.Show(text, LocalizationService.Translate(titleKey), MessageBoxButton.OK, image);
}
