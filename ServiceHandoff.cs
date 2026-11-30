using System.Threading;

namespace TIMonitor;

/// <summary>
/// Die Absprache zwischen der Dienstinstanz (Rechnerstart, niemand angemeldet) und der
/// Anzeige (normale Anmeldung). Beide wollen dieselbe Ueberwachung – einmal, nicht zweimal.
///
/// Sie laeuet so: Wer die App-Muetze haelt, ueberwacht. Die Dienstinstanz greift zuerst zu.
/// Kommt jemand am Rechner an, startet dort die App mit Fenster und erhaelt die Muetze nicht.
/// Stattdessen wartet sie, bis die Dienstinstanz ihre Ueberwachung aufgibt und faehrt – dann
/// uebernimmt die Anzeige die Muetze.
///
/// Die Namen liegen hier, damit beide Seiten sich nicht aus den Augen verlieren.
/// </summary>
public static class ServiceHandoff
{
    /// <summary>Zeichen, dass eine Dienstinstanz ueberwacht. Ihr Dasein macht die Uebergabe lohnend.</summary>
    public const string ServiceMarkerSuffix = "TIMonitor_ServiceInstance";

    /// <summary>
    /// Dauer, die die Anzeige wartet, bis die Dienstinstanz die Muetze frei gibt. Der Dienst
    /// schaut alle zwei Sekunden nach der Konsole, also faellt die Uebergabe meist nach
    /// gut zwei Sekunden. Laenger zu warten haelt die Anzeige nur beim Start fest.
    /// </summary>
    public static readonly TimeSpan TakeoverPatience = TimeSpan.FromSeconds(5);

    /// <summary>Muetze der Dienstinstanz – an derselben Stelle wie der Rest der App.</summary>
    public static string MarkerName(string ns) => ns + ServiceMarkerSuffix;

    /// <summary>
    /// Steht eine Dienstinstanz unter Beobachtung? Die Anzeige entscheidet damit, ob sich ein
    /// Abwarten ueberhaupt lohnt, oder ob sie nur einer zweiten Anzeige begegnet.
    /// </summary>
    public static bool IsServiceRunning()
    {
        // TryOpenExisting, nicht "new Mutex": die Konstruktion wuerde den Namen sonst
        // selbst anlegen und beim naechsten Blick gleich die eigene Spur finden.
        foreach (var ns in new[] { @"Global\", @"Local\" })
        {
            if (Mutex.TryOpenExisting(MarkerName(ns), out var found))
            {
                found.Dispose();
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Wartet, bis die Dienstinstanz ihre Muetze frei gibt, und uebernimmt sie. Ein Erfolg
    /// ist die Muetze selbst – die Anzeige haelt sie, nicht eine neue. Ein Misserfolg ist
    /// null: die Dienstinstanz ueberwacht weiterhin, und es bleibt alles beim Alten.
    /// </summary>
    public static Mutex? TryTakeOverFromService(TimeSpan patience)
    {
        var deadline = Environment.TickCount64 + (long)patience.TotalMilliseconds;
        while (Environment.TickCount64 < deadline)
        {
            Thread.Sleep(150);
            var mutex = App.TryAcquireAppMutex();
            if (mutex is not null)
                return mutex;
        }
        return null;
    }
}
