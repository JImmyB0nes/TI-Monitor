using System.Globalization;
using Xunit;

namespace TIMonitor.Tests;

public sealed class LocalizationTests
{
    private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

    [Fact]
    public void GermanCultureKeepsGermanText() =>
        Assert.Equal("Einstellungen", LocalizationService.Translate("Einstellungen", CultureInfo.GetCultureInfo("de-DE")));

    [Fact]
    public void EnglishCultureTranslatesExactUiKeys()
    {
        Assert.Equal("Settings", LocalizationService.Translate("Einstellungen", En));
        Assert.Equal("About TI-Monitor…", LocalizationService.Translate("Über TI-Monitor…", En));
        Assert.Equal("Install update", LocalizationService.Translate("Update installieren", En));
        Assert.Equal("Connector monitoring active", LocalizationService.Translate("Konnektor-Überwachung aktiv", En));
        Assert.Equal("Checking for a new version …", LocalizationService.Translate("Prüfe auf neue Version …", En));
    }

    [Fact]
    public void NonGermanCulturesUseEnglishFallback()
    {
        Assert.False(LocalizationService.IsGermanCulture(CultureInfo.GetCultureInfo("fr-FR")));
        Assert.Equal("Settings", LocalizationService.Translate("Einstellungen", CultureInfo.GetCultureInfo("en-GB")));
    }

    [Fact]
    public void Translation_is_exact_match_only()
    {
        // Teilstrings duerfen nicht ersetzt werden (sonst "Einstellungenfenster" → "Settingsfenster").
        Assert.Equal("Einstellungenfenster", LocalizationService.Translate("Einstellungenfenster", En));
        Assert.Equal("Update", LocalizationService.Translate("Update", En));
    }

    [Fact]
    public void TranslateMessage_TranslatesKnownUpdatePrefixOnly()
    {
        Assert.Equal("Update check failed: boom", LocalizationService.TranslateMessage("Update-Prüfung fehlgeschlagen: boom", En));
        Assert.Equal("davon bleibt unverändert", LocalizationService.TranslateMessage("davon bleibt unverändert", En));
    }

    [Fact]
    public void Update_failure_hint_names_the_new_settings_folder() =>
        Assert.Contains(@"%AppData%\TIMonitor\update-install.log",
            LocalizationService.Translate(@"Das automatische Update konnte nicht abgeschlossen werden. Die bisherige Version wurde wieder gestartet. Details stehen in %AppData%\TIMonitor\update-install.log.", En));

    [Fact]
    public void DeadPlaceholderUpdateVersionKey_IsRemoved()
    {
        var dead = "Version {result.LatestVersion} ist verfügbar. Aktuell installiert: {result.CurrentVersion}.";
        Assert.Equal(dead, LocalizationService.Translate(dead, En));
    }
}
