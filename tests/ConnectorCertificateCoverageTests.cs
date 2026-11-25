using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Xunit;

namespace TIMonitor.Tests;

/// <summary>Konnektor-Zertifikat (gSMC-K) und zusaetzlich hinterlegte Clientsystem-Zertifikate.</summary>
public sealed class ConnectorCertificateCoverageTests
{
    private static readonly DateTime Now = new(2026, 11, 25, 10, 0, 0);

    private static ConnectorSnapshot Snapshot(DateTime? connectorNotAfter) => new()
    {
        RetrievedAt = Now,
        ServerCertificateSubject = "CN=konnektor.example",
        ServerCertificateThumbprint = "AABBCC",
        ServerCertificateNotAfter = connectorNotAfter
    };

    private static WatchedCertificate Watched(string thumb, int days, string label = "Empfang") => new()
    {
        Label = label,
        Subject = "CN=cs-" + thumb,
        NotAfter = Now.AddDays(days),
        Thumbprint = thumb
    };

    [Fact]
    public void Connector_certificate_is_collected_from_the_tls_handshake()
    {
        var subject = Assert.Single(ConnectorCertificateExpiry.Collect(Snapshot(Now.AddDays(400)), null, null));
        Assert.Equal(ConnectorCertificateKind.Connector, subject.Kind);
        Assert.Equal(Now.AddDays(400), subject.NotAfter);
    }

    [Fact]
    public void Without_tls_there_is_no_connector_certificate() =>
        Assert.Empty(ConnectorCertificateExpiry.Collect(Snapshot(null), null, null));

    [Fact]
    public void Connector_certificate_warns_with_end_of_life_hint()
    {
        var ledger = new ConnectorWarningLedger();
        var alert = Assert.Single(ConnectorCertificateExpiry.Evaluate(
            ConnectorCertificateExpiry.Collect(Snapshot(Now.AddDays(25)), null, null), ledger, Now));
        Assert.Contains("gSMC-K", alert.Title);
        Assert.Equal(ToastUrgency.Warning, alert.Urgency);
    }

    [Fact]
    public void Watched_certificates_are_collected_with_their_name()
    {
        var subjects = ConnectorCertificateExpiry.Collect(Snapshot(null), null, null,
            [Watched("1111AAAA2222", 60, "Empfang"), Watched("3333BBBB4444", 300, "PVS-Server")]);
        Assert.Equal(2, subjects.Count);
        Assert.All(subjects, s => Assert.Equal(ConnectorCertificateKind.WatchedClientSystem, s.Kind));
        Assert.Contains(subjects, s => s.Label == "Empfang" && s.Key.EndsWith("1111AAAA2222", StringComparison.Ordinal));
    }

    [Fact]
    public void The_apps_own_p12_is_not_reported_twice()
    {
        var own = Watched("1111AAAA2222", 60) with { Subject = "CN=app" };
        var subjects = ConnectorCertificateExpiry.Collect(Snapshot(null), "CN=app", own.NotAfter, [own]);
        Assert.Equal(ConnectorCertificateKind.ClientSystem, Assert.Single(subjects).Kind);
    }

    [Fact]
    public void Home_assistant_gets_a_sensor_for_connector_and_each_watched_certificate()
    {
        var input = new HomeAssistantInput("Praxis", true, Snapshot(Now.AddDays(700)), [], null, null, true, null, Now)
        {
            WatchedCertificates = [Watched("ABCDEF0123456789", 90, "Empfang")]
        };
        var states = HomeAssistantStates.Build(input).ToDictionary(e => e.EntityId);

        Assert.Equal("700", states["sensor.timonitor_praxis_konnektor_ablauf"].State);
        Assert.Equal("90", states["sensor.timonitor_praxis_clientsystem_abcdef01_ablauf"].State);
    }

    [Fact]
    public void Watched_certificate_settings_survive_clone_independently()
    {
        var settings = new ConnectorSettings();
        settings.WatchedCertificates.Add(Watched("1111AAAA2222", 60));
        var copy = settings.Clone();
        copy.WatchedCertificates.Clear();
        Assert.Single(settings.WatchedCertificates);
    }

    [Fact]
    public void Reader_accepts_der_and_pem_and_keeps_only_metadata()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest("CN=Arbeitsplatz Empfang", key, HashAlgorithmName.SHA256);
        using var cert = request.CreateSelfSigned(Now.AddDays(-1), Now.AddDays(365));

        var dir = Path.Combine(Path.GetTempPath(), "timonitor-cert-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var der = Path.Combine(dir, "empfang.cer");
            File.WriteAllBytes(der, cert.Export(X509ContentType.Cert));
            var pem = Path.Combine(dir, "empfang.pem");
            File.WriteAllText(pem, cert.ExportCertificatePem());

            var fromDer = WatchedCertificateReader.Read(der, null, " Empfang ");
            var fromPem = WatchedCertificateReader.Read(pem, null);

            Assert.Equal("Empfang", fromDer.Label);
            Assert.Equal("CN=Arbeitsplatz Empfang", fromDer.Subject);
            Assert.Equal(fromDer.Thumbprint, fromPem.Thumbprint);
            Assert.Equal(64, fromDer.Thumbprint.Length);
            Assert.Equal("Arbeitsplatz Empfang", fromPem.DisplayName);
            Assert.False(WatchedCertificateReader.IsPkcs12(der));
            Assert.True(WatchedCertificateReader.IsPkcs12("x.PFX"));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }
}
