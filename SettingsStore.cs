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

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                var defaults = new AppSettings();
                defaults.EnsureDefaults();
                return defaults;
            }

            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
                           ?? new AppSettings();
            settings.EnsureDefaults();
            return settings;
        }
        catch
        {
            var defaults = new AppSettings();
            defaults.EnsureDefaults();
            return defaults;
        }
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            settings.EnsureDefaults();
            Directory.CreateDirectory(SettingsDirectory);
            AtomicJsonStore.Write(SettingsPath, settings, JsonOptions);
        }
        catch
        {
            // Einstellungen sind optional – Fehler still ignorieren
        }
    }
}
