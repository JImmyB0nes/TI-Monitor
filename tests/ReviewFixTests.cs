using Xunit;

namespace TIMonitor.Tests;

/// <summary>Absicherung der Befunde aus der Gesamtpruefung.</summary>
public sealed class ReviewFixTests
{
    private static readonly DateTime Now = new(2026, 11, 25, 10, 0, 0);

    [Fact]
    public void Update_script_escapes_percent_signs_in_paths()
    {
        var profile = Path.Combine(Path.GetTempPath(), "50%Rabatt");
        var setup = Path.Combine(profile, "TIMonitor-1.2.0-Setup.exe");
        var app = Path.Combine(profile, "Programs", "TIMonitor", "TIMonitor.exe");
        var script = UpdateInstallerLauncher.BuildScript(1234, setup, app,
            Path.Combine(profile, "update-install.log"), Path.Combine(profile, "Backup"));
        Assert.Contains(setup.Replace("%", "%%"), script);
        Assert.DoesNotContain("50%Rabatt", script.Replace("50%%Rabatt", ""));
    }

    [Fact]
    public void Configuration_baseline_is_reset_when_the_connector_address_changes()
    {
        var state = new ConnectorConfigurationDiff.State { Connector = "10.0.0.1" };
        Assert.True(ConnectorConfigurationDiff.BelongsTo(state, " 10.0.0.1 "));
        Assert.False(ConnectorConfigurationDiff.BelongsTo(state, "10.0.0.2"));
        // Alte Staende ohne Adresse: kein Fehlalarm nach dem Update.
        Assert.True(ConnectorConfigurationDiff.BelongsTo(new ConnectorConfigurationDiff.State(), "10.0.0.2"));
        Assert.True(ConnectorConfigurationDiff.BelongsTo(null, "10.0.0.2"));
    }

    [Fact]
    public void Warning_ledger_missing_file_is_an_empty_ledger_and_corrupt_file_is_set_aside()
    {
        var dir = Path.Combine(Path.GetTempPath(), "timonitor-ledger-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, "connector-warnings.json");
            Assert.True(ConnectorWarningStore.TryLoad(path, out var empty));
            Assert.Empty(empty.CertificateStages);

            File.WriteAllText(path, "{ kein json");
            Assert.True(ConnectorWarningStore.TryLoad(path, out var fresh));
            Assert.Empty(fresh.CertificateStages);
            Assert.True(File.Exists(path + ".corrupt"));

            File.WriteAllText(path, "{\"certificateStages\":{\"SmcB:1|20270101\":30}}");
            Assert.True(ConnectorWarningStore.TryLoad(path, out var stored));
            Assert.Equal(30, stored.CertificateStages["SmcB:1|20270101"]);
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void History_uses_the_configured_certificate_warning_days()
    {
        var snapshot = new ConnectorSnapshot
        {
            Cards = [new ConnectorCard { CardType = "SMC-B", Iccsn = "80276001", CardHandle = "h1", CertificateExpirationDate = Now.AddDays(45) }]
        };
        var strict = new ConnectorHistoryFile();
        ConnectorHistoryStore.Apply(strict, snapshot, Now, warningDays: 14);
        Assert.DoesNotContain(strict.Hours.Single().States.Keys, k => k.StartsWith("cert-", StringComparison.Ordinal));

        var wide = new ConnectorHistoryFile();
        ConnectorHistoryStore.Apply(wide, snapshot, Now, warningDays: 60);
        Assert.Contains(wide.Hours.Single().States.Keys, k => k.StartsWith("cert-", StringComparison.Ordinal));
    }

    [Fact]
    public void Changed_pin_is_flagged_on_the_untrusted_server_exception()
    {
        Assert.False(new ConnectorUntrustedServerException("AA", "CN=k", Now).PinChanged);
        var changed = new ConnectorUntrustedServerException("AA", "CN=k", Now, pinChanged: true);
        Assert.True(changed.PinChanged);
        Assert.Contains("geändert", changed.Message);
    }

    [Fact]
    public void Update_script_switches_to_utf8_and_uses_crlf()
    {
        var profile = Path.Combine(Path.GetTempPath(), "Jürgen");
        var script = UpdateInstallerLauncher.BuildScript(1234, Path.Combine(profile, "TIMonitor-1.2.0-Setup.exe"),
            Path.Combine(profile, "Programs", "TIMonitor", "TIMonitor.exe"), Path.Combine(profile, "update.log"));
        Assert.StartsWith("@echo off\r\nchcp 65001 >nul\r\n", script);
        Assert.Contains("Jürgen", script);
        Assert.DoesNotContain("\n", script.Replace("\r\n", ""));
    }

    [Fact]
    public void Attribute_changes_count_for_send_changes_immediately()
    {
        HomeAssistantEntity Status(params string[] hints) =>
            new("sensor.timonitor_x_status", "warnung", new Dictionary<string, object?> { ["hinweise"] = hints, ["friendly_name"] = "x" }) { Key = "status" };
        var one = HomeAssistantPushPolicy.Signature([Status("SMC-B läuft ab")]);
        var two = HomeAssistantPushPolicy.Signature([Status("SMC-B läuft ab", "HBA läuft ab")]);
        Assert.NotEqual(one, two);
        Assert.Equal(one, HomeAssistantPushPolicy.Signature([Status("SMC-B läuft ab")]));
    }

    [Fact]
    public void Long_expired_certificate_is_reported_once_not_on_every_poll()
    {
        var snapshot = new ConnectorSnapshot
        {
            Cards = [new ConnectorCard { CardType = "SMC-KT", Iccsn = "80276003600000125111", CardHandle = "kt", CertificateExpirationDate = Now.AddDays(-90) }]
        };
        var ledger = new ConnectorWarningLedger();
        var first = ConnectorCertificateExpiry.Evaluate(ConnectorCertificateExpiry.Collect(snapshot, null, null), ledger, Now);
        var second = ConnectorCertificateExpiry.Evaluate(ConnectorCertificateExpiry.Collect(snapshot, null, null), ledger, Now.AddMinutes(5));
        Assert.Single(first);
        Assert.Empty(second);
    }

    [Fact]
    public void Ledger_entries_of_removed_certificates_are_still_pruned()
    {
        var ledger = new ConnectorWarningLedger();
        ledger.CertificateStages["SmcB:alt|20250101"] = 0;
        ConnectorCertificateExpiry.Evaluate([], ledger, Now);
        Assert.Empty(ledger.CertificateStages);
    }
}
