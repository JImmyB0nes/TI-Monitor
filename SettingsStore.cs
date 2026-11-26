using System.Threading;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TIMonitor;

public sealed class AppSettings
{
    /// <summary>
    /// UI language: "system" follows Windows, "de" forces German, "en" forces English.
    /// </summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = "system";

    [JsonPropertyName("darkMode")]
    public bool DarkMode { get; set; }

    [JsonPropertyName("autoStart")]
    public bool AutoStart { get; set; }

    /// <summary>
    /// Sekunden, die die Ueberwachung nach dem Windows-Autostart wartet (Netz bereit werden
    /// lassen). Gilt nicht, wenn die App von Hand gestartet wird.
    /// </summary>
    [JsonPropertyName("autostartDelaySeconds")]
    public int AutostartDelaySeconds { get; set; } = StartupDelay.DefaultSeconds;

    /// <summary>
    /// Downloads verified releases and installs them silently after the app closes.
    /// Default is opt-in to keep update control with the user.
    /// </summary>
    [JsonPropertyName("autoInstallUpdates")]
    public bool AutoInstallUpdates { get; set; }

    /// <summary>Last release whose automatic installer could not be started successfully.</summary>
    [JsonPropertyName("lastAutoInstallFailureVersion")]
    public string? LastAutoInstallFailureVersion { get; set; }

    /// <summary>UTC time before which the same failed automatic update is not retried.</summary>
    [JsonPropertyName("autoInstallRetryAfterUtc")]
    public DateTime? AutoInstallRetryAfterUtc { get; set; }

    /// <summary>Windows-Toasts (bzw. Balloons). Default: an; im Tray-Menü umschaltbar.</summary>
    [JsonPropertyName("notificationsEnabled")]
    public bool NotificationsEnabled { get; set; } = true;

    /// <summary>Zugang zum Konnektor, Ueberwachung und Home Assistant.</summary>
    [JsonPropertyName("connector")]
    public ConnectorSettings Connector { get; set; } = new();

    public void EnsureDefaults()
    {
        Connector ??= new ConnectorSettings();
    }
}

public static class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static string SettingsDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TIMonitor");

    public static string SettingsPath =>
        Path.Combine(SettingsDirectory, "settings.json");

    public static string SettingsDirectoryPath => SettingsDirectory;

    public static bool Exists => File.Exists(SettingsPath);

    /// <summary>
    /// True, solange eine vorhandene settings.json nicht gelesen werden konnte. Dann wird nicht
    /// gespeichert – sonst ueberschrieben die Standardwerte Konnektor-Zugang, Pin und Passwoerter.
    /// </summary>
    public static bool SaveBlocked { get; private set; }

    public static AppSettings Load()
    {
        var defaults = new AppSettings();
        defaults.EnsureDefaults();
        if (!File.Exists(SettingsPath))
        {
            SaveBlocked = false;
            return defaults;
        }

        // Kurz gesperrt (Virenscanner, Sicherung, Anmeldung): einige Male nachfassen.
        string? json = null;
        for (var attempt = 0; attempt < 10 && json is null; attempt++)
        {
            try
            {
                json = File.ReadAllText(SettingsPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Thread.Sleep(200);
            }
            catch (Exception ex)
            {
                // Unerwartet (z. B. Sicherheitsrichtlinie): nicht abstuerzen, aber auch nichts
                // ueberschreiben – wie bei einer gesperrten Datei.
                App.LogUnhandled("SettingsLoad", ex);
                break;
            }
        }
        if (json is null)
        {
            SaveBlocked = true;
            return defaults;
        }

        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            settings.EnsureDefaults();
            SaveBlocked = false;
            return settings;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException or InvalidOperationException)
        {
            // Kaputt statt gesperrt: beiseitelegen, damit nichts verloren geht, dann neu beginnen.
            try
            {
                File.Copy(SettingsPath, Path.Combine(SettingsDirectory, $"settings.corrupt-{DateTime.Now:yyyyMMdd-HHmmss}.json"), overwrite: true);
            }
            catch
            {
                // Sicherung ist best effort.
            }
            SaveBlocked = false;
            return defaults;
        }
    }

    public static void Save(AppSettings settings)
    {
        if (SaveBlocked)
        {
            App.LogUnhandled("SettingsSave", new IOException("settings.json war beim Start nicht lesbar – Speichern ausgesetzt, um sie nicht zu überschreiben."));
            return;
        }
        try
        {
            settings.EnsureDefaults();
            Directory.CreateDirectory(SettingsDirectory);
            AtomicJsonStore.Write(SettingsPath, settings, JsonOptions);
        }
        catch
        {
            // Speichern ist best effort – die laufenden Werte bleiben im Speicher.
        }
    }
}
