using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace TIMonitor;

/// <summary>
/// Liest ein zusaetzlich zu ueberwachendes Clientsystem-Zertifikat aus einer Datei. Behalten
/// werden nur Inhaber, Ablaufdatum und Fingerprint – kein Schluessel, kein Passwort.
/// </summary>
public static class WatchedCertificateReader
{
    public const string FileFilter =
        "Zertifikate (*.cer;*.crt;*.pem;*.der;*.p12;*.pfx)|*.cer;*.crt;*.pem;*.der;*.p12;*.pfx|Alle Dateien (*.*)|*.*";

    /// <summary>Braucht die Datei ein Passwort (PKCS#12)?</summary>
    public static bool IsPkcs12(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".p12" or ".pfx";

    public static WatchedCertificate Read(string path, string? password, string label = "")
    {
        if (IsPkcs12(path))
        {
            var credentials = ConnectorClient.LoadClientCertificate(path, password);
            var der = credentials.ChainDer.FirstOrDefault()
                ?? throw new InvalidDataException(LocalizationService.Pick("Die P12-Datei enthält kein Zertifikat.", "The P12 file contains no certificate."));
            return new WatchedCertificate
            {
                Label = label.Trim(),
                Subject = credentials.Subject,
                NotAfter = credentials.NotAfter,
                Thumbprint = Convert.ToHexString(SHA256.HashData(der)),
                SourceFile = path
            };
        }

        using var cert = LoadPublicCertificate(File.ReadAllBytes(path));
        return From(cert, path, label);
    }

    /// <summary>DER oder PEM (eine Datei mit einem Zertifikat).</summary>
    internal static X509Certificate2 LoadPublicCertificate(byte[] data)
    {
        var text = System.Text.Encoding.ASCII.GetString(data);
        if (text.Contains("-----BEGIN CERTIFICATE-----", StringComparison.Ordinal))
            return X509Certificate2.CreateFromPem(text);
        return X509CertificateLoader.LoadCertificate(data);
    }

    internal static WatchedCertificate From(X509Certificate2 cert, string path, string label) => new()
    {
        Label = label.Trim(),
        Subject = cert.Subject,
        NotAfter = cert.NotAfter,
        Thumbprint = Convert.ToHexString(SHA256.HashData(cert.RawData)),
        SourceFile = path
    };
}
