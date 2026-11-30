using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace TIMonitor;

/// <summary>
/// Centralized UI localization. German is the default; every other system language
/// uses the English fallback so the application is never shown half-translated.
/// </summary>
public static class LocalizationService
{
    private static string _language = "system";

    public static bool IsGerman => _language switch
    {
        "de" => true,
        "en" => false,
        _ => IsGermanCulture(CultureInfo.CurrentUICulture)
    };

    public static CultureInfo DisplayCulture => _language switch
    {
        "de" => CultureInfo.GetCultureInfo("de-DE"),
        "en" => CultureInfo.GetCultureInfo("en-US"),
        _ => CultureInfo.CurrentUICulture
    };

    public static void Configure(string? language)
    {
        _language = language?.Trim().ToLowerInvariant() switch
        {
            "de" => "de",
            "en" => "en",
            _ => "system"
        };
    }

    /// <summary>Inline-Übersetzung für dynamische Texte (z. B. Konnektor-Meldungen mit Werten).</summary>
    public static string Pick(string german, string english) => IsGerman ? german : english;

    public static bool IsGermanCulture(CultureInfo? culture) =>
        string.Equals((culture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName, "de", StringComparison.OrdinalIgnoreCase);

    private static readonly IReadOnlyDictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Über TI-Monitor"] = "About TI-Monitor",
        ["Über TI-Monitor…"] = "About TI-Monitor…",
        ["Jetzt aktualisieren"] = "Refresh now",
        ["Einstellungen…"] = "Settings…",
        ["Einstellungen"] = "Settings",
        ["Verbindung"] = "Connection",
        ["Dienste"] = "Services",
        ["Update installieren"] = "Install update",
        ["Beenden"] = "Exit",
        ["Autostart: aus"] = "Autostart: off",
        ["Autostart: an"] = "Autostart: on",
        ["Benachrichtigungen: aus"] = "Notifications: off",
        ["Benachrichtigungen: an"] = "Notifications: on",
        ["Darstellung, Startverhalten, Updates und Benachrichtigungen"] = "Appearance, startup behavior, updates and notifications",
        ["Sprache"] = "Language",
        ["Sprache der Oberfläche auswählen"] = "Choose the interface language",
        ["Automatisch (Windows-Systemsprache)"] = "Automatic (Windows display language)",
        ["Deutsch"] = "German",
        ["Die Auswahl wird nach einem Neustart der App übernommen."] = "Your selection will take effect after restarting the app.",
        ["Die Auswahl wurde gespeichert und wird nach einem Neustart der App übernommen."] = "Your selection was saved and will take effect after restarting the app.",
        ["Jetzt neu starten"] = "Restart now",
        ["Die App konnte nicht neu gestartet werden. Bitte schließen und öffnen Sie sie manuell."] = "The app could not be restarted. Please close and reopen it manually.",
        ["Neustart nicht möglich"] = "Restart unavailable",
        ["Darstellung"] = "Appearance",
        ["Oberfläche der Anwendung"] = "Application appearance",
        ["Dunkelmodus"] = "Dark mode",
        ["Start"] = "Startup",
        ["Beim Anmelden automatisch starten (mit --tray)"] = "Start automatically when signing in (with --tray)",
        ["Autostart"] = "Autostart",
        ["Dauerbetrieb"] = "Continuous operation",
        ["Als Auftrag beim Rechnerstart – läuft auch ohne Anmeldung weiter"] = "Runs as a task at system start, also without a sign-in",
        ["Beim Start des Rechners laufen"] = "Run at system start",
        ["Windows-Kennwort"] = "Windows password",
        ["Wird nur beim Anlegen des Auftrags gebraucht und nur vom Taskplaner verwahrt, nicht von der App."] = "Only needed when creating the task and kept by Task Scheduler, not by the app.",
        ["Der Auftrag überwacht dann ohne Fenster und ohne Symbol in der Taskleiste. Sobald jemand am Rechner angemeldet wird, übernimmt die normale App."] = "The task then monitors without a window or tray icon. Once someone signs in, the regular app takes over.",
        ["Auftrag ist eingerichtet. Laeuft bei jedem Rechnerstart."] = "Task is installed. Runs on every boot.",
        ["Nicht eingerichtet."] = "Not installed.",
        ["Der Auftrag laeuft beim naechsten Rechnerstart."] = "The task will run at the next system start.",
        ["Der Auftrag ist entfernt."] = "The task has been removed.",
        ["Updates"] = "Updates",
        ["Beim Start wird automatisch nach einer neuen Version gesucht."] = "A new version is checked automatically at startup.",
        ["Updates automatisch installieren"] = "Install updates automatically",
        ["Neue Releases werden heruntergeladen, per SHA-256 geprüft und nach dem Beenden der App ohne Assistent installiert."] = "New releases are downloaded, verified with SHA-256 and installed after the app closes, without a wizard.",
        ["Aktuelle Version wird beim Start automatisch geprüft."] = "The current version is checked automatically at startup.",
        ["Nach Updates suchen"] = "Check for updates",
        ["Benachrichtigungen"] = "Notifications",
        ["Schließen"] = "Close",
        ["Funktionen"] = "Features",
        ["Kontakt / Support"] = "Contact / Support",
        ["Fragen oder Feedback? Gern über die Projektseite."] = "Questions or feedback? Please use the project page.",
        ["Homepage öffnen"] = "Open homepage",
        ["Hinweis"] = "Notice",
        ["TI-Status öffnen · Fachportal"] = "Open TI status · Fachportal",
        ["14 Tage"] = "14 days",
        ["Übersicht"] = "Overview",
        ["Stunden"] = "Hours",
        ["Ereignisse"] = "Events",
        ["Stunde"] = "Hour",
        ["OK"] = "OK",
        ["Störung"] = "Outage",
        ["keine Daten"] = "no data",
        ["Die Update-Prüfung ist fehlgeschlagen."] = "The update check failed.",
        ["API nicht erreichbar"] = "API unavailable",
        ["Updates prüfen"] = "Check updates",
        ["Der Installer wird gerade noch erstellt. Bitte in wenigen Minuten erneut prüfen."] = "The installer is still being created. Please check again in a few minutes.",
        ["Update wird vorbereitet"] = "Preparing update",
        ["Automatisches Update fehlgeschlagen"] = "Automatic update failed",
        ["Nächster Versuch frühestens in 6 Stunden."] = "The next attempt will be made in 6 hours at the earliest.",
        ["Update verfügbar"] = "Update available",
        ["Update fehlgeschlagen"] = "Update failed",
        ["wird vorbereitet"] = "is being prepared",
        ["von"] = "of",
        ["Fokus:"] = "Focus:",
        ["Die Versionsnummer des Releases konnte nicht gelesen werden."] = "The release version could not be read.",
        ["Update-Prüfung fehlgeschlagen:"] = "Update check failed:",
        ["Download oder Start fehlgeschlagen:"] = "Download or launch failed:",
        ["Authenticode-Prüfung fehlgeschlagen:"] = "Authenticode check failed:",
        ["Starte Setup …"] = "Starting setup …",
        ["Keine Download-URL vorhanden."] = "No download URL is available.",
        ["Die Update-URL verweist nicht auf eine Setup.exe. Bitte die Release-Seite manuell öffnen."] = "The update URL does not point to a setup executable. Please open the release page manually.",
        ["Lade Setup herunter …"] = "Downloading setup …",
        ["Der Installer ist ungewöhnlich groß und wurde aus Sicherheitsgründen abgebrochen."] = "The installer is unusually large and was cancelled for security reasons.",
        ["Der Installer überschreitet das Größenlimit von 500 MB."] = "The installer exceeds the 500 MB size limit.",
        ["Prüfe Setup-Datei …"] = "Checking setup file …",
        ["Installiere Update …"] = "Installing update …",
        ["Das Update wird nach dem Beenden der App automatisch installiert und anschließend gestartet."] = "The update will be installed automatically after the app closes, then started again.",
        ["Setup wurde gestartet."] = "Setup was started.",
        ["Der Pfad der laufenden Anwendung konnte nicht bestimmt werden."] = "The path of the running application could not be determined.",
        ["Der Update-Starter konnte nicht gestartet werden."] = "The update launcher could not be started.",
        ["Die Prüfsumme des Updates fehlt."] = "The update checksum is missing.",
        ["Für den Installer wurde keine passende Prüfsumme gefunden."] = "No matching checksum was found for the installer.",
        ["Die Prüfsumme des Updates stimmt nicht überein."] = "The update checksum does not match.",
        ["Prüfsumme konnte nicht geprüft werden:"] = "Checksum could not be checked:",
        ["Jetzt den Setup-Installer herunterladen und starten?"] = "Download and start the setup installer now?",
        ["Die Prüfsummen-URL ist nicht erlaubt."] = "The checksum URL is not allowed.",
        ["Update-Prüfung fehlgeschlagen."] = "Update check failed.",
        ["Zeitüberschreitung bei der Update-Prüfung. Bitte Internetverbindung oder Proxy prüfen und später erneut versuchen."] = "The update check timed out. Please check your internet connection or proxy and try again later.",
        ["Zeitüberschreitung beim Herunterladen des Updates. Bitte Internetverbindung oder Proxy prüfen und später erneut versuchen."] = "Downloading the update timed out. Please check your internet connection or proxy and try again later.",
        ["Unerwarteter Fehler:"] = "Unexpected error:",
        ["Ein unerwarteter Fehler ist aufgetreten. Die App läuft weiter."] = "An unexpected error occurred. The app keeps running.",
        ["Fehler"] = "Error",
        ["Benachrichtigungen aktiviert"] = "Notifications enabled",
        ["Autor: Randy Carter / R.C.  ·  © 2026"] = "Author: Randy Carter / R.C.  ·  © 2026",
        ["Update"] = "Update",
        ["Version"] = "Version",
        ["ist verfügbar. Aktuell installiert:"] = "is available. Currently installed:",
        ["Konnektor"] = "Connector",
        ["Diagnosebericht in die Zwischenablage kopieren"] = "Copy diagnostic report to clipboard",
        ["Noch nicht verbunden"] = "Not connected yet",
        ["Zugangsdaten eintragen und „Speichern & verbinden“ wählen."] = "Enter the credentials and choose “Save & connect”.",
        ["Hinweise"] = "Notices",
        ["Konnektor-Adresse"] = "Connector address",
        ["TLS (https)"] = "TLS (https)",
        ["Client-Zertifikat (.p12)"] = "Client certificate (.p12)",
        ["Durchsuchen…"] = "Browse…",
        ["Leer lassen, um das gespeicherte Passwort zu behalten"] = "Leave empty to keep the saved password",
        ["Gespeichertes Passwort entfernen"] = "Remove saved password",
        ["Mandant-ID"] = "Tenant ID (MandantId)",
        ["Clientsystem-ID"] = "Client system ID",
        ["Arbeitsplatz-ID"] = "Workplace ID",
        ["Benutzer-ID (optional)"] = "User ID (optional)",
        ["Erweitert"] = "Advanced",
        ["Basic-Auth Benutzer"] = "Basic auth user",
        ["Basic-Auth Passwort"] = "Basic auth password",
        ["Dienst-Endpunkte auf diese Adresse umleiten (empfohlen)"] = "Redirect service endpoints to this address (recommended)",
        ["connector.sds enthält oft interne Hostnamen, die vom Arbeitsplatz nicht auflösbar sind"] = "connector.sds often contains internal host names that cannot be resolved from the workstation",
        ["Konnektor-TLS-Zertifikat"] = "Connector TLS certificate",
        ["nicht gepinnt"] = "not pinned",
        ["Vertrauen zurücksetzen"] = "Reset trust",
        ["Konnektor-Anbindung aktiv"] = "Connector integration enabled",

        ["Konnektor-Fenster öffnen"] = "Open connector window",
        ["Einrichten"] = "Set up",
        ["Erreichbar"] = "Reachable",
        ["Live-Ereignisse"] = "Live events",
        ["Zertifikate"] = "Certificates",
        ["Diagnose"] = "Diagnostics",
        ["Bitte warten …"] = "Please wait …",
        ["Karte ein/aus und Terminals werden über CETP gemeldet, sobald ein Abo steht."] = "Card inserted/removed and terminals are reported via CETP once a subscription is active.",
        ["Noch keine Ereignisse empfangen."] = "No events received yet.",
        // Konnektor-Fenster (Neugestaltung)
        ["Ablaufkalender (.ics)"] = "Expiry calendar (.ics)",
        ["Alle Zertifikatsabläufe als Kalenderdatei (.ics) für Outlook bzw. den Kalender speichern – mit Erinnerungen 90, 30 und 7 Tage vorher"] = "Save all certificate expiry dates as a calendar file (.ics) for Outlook or your calendar – with reminders 90, 30 and 7 days before",
        ["Ab wie vielen Resttagen ein Zertifikat als bald ablaufend gilt."] = "Number of remaining days from which a certificate counts as expiring soon.",
        ["Ablauf des letzten Abrufs"] = "Log of the last query",
        ["Abstand zwischen zwei Abrufen im Hintergrund."] = "Time between two background queries.",
        ["Adresse des Konnektors und Client-Zertifikat dieses Arbeitsplatzes."] = "Connector address and client certificate of this workstation.",
        ["Aufrufkontext"] = "Call context",
        ["Aus connector.sds und GetResourceInformation"] = "From connector.sds and GetResourceInformation",
        ["Aus connector.sds – Name, Version und Erreichbarkeit der angebotenen Dienste"] = "From connector.sds – name, version and endpoints of the offered services",
        ["Bereiche"] = "Sections",
        ["Dienstverzeichnis"] = "Service directory",
        ["Dienstverzeichnis des Konnektors und Protokoll des letzten Abrufs."] = "Service directory of the connector and log of the last query.",
        ["Für Timeline und Störungsdauer im Konnektor-Fenster"] = "For timeline and outage duration in the connector window",
        ["Genau die Werte aus der Konnektor-Administration verwenden. Erlaubt sind A-Z, a-z, 0-9, - und _, 1–64 Zeichen."] = "Use exactly the values from the connector administration. Allowed: A-Z, a-z, 0-9, - and _, 1–64 characters.",
        ["Gepinntes TLS-Zertifikat"] = "Pinned TLS certificate",
        ["Gesteckte Karten"] = "Inserted cards",
        ["IP oder Hostname, optional mit Port, z. B. 192.168.1.10 oder 10.0.0.5:8443"] = "IP or host name, optionally with port, e.g. 192.168.1.10 or 10.0.0.5:8443",
        ["Intervall"] = "Interval",
        ["Kartenterminals, ihre Verbindung und die gesteckten Karten."] = "Card terminals, their connection and the inserted cards.",
        ["Meldet Störungen auch bei geschlossenem Fenster."] = "Reports problems even while the window is closed.",
        ["Min."] = "min",
        ["Noch kein Client-Zertifikat geladen."] = "No client certificate loaded yet.",
        ["Nur A-Z, a-z, 0-9, - und _. Punkte oder Leerzeichen quittieren viele Konnektoren mit 4000 Syntaxfehler"] = "Only A-Z, a-z, 0-9, - and _. Many connectors reject dots or spaces with error 4000 (syntax error)",
        ["Nur, wenn der Konnektor Benutzer/Passwort statt eines Zertifikats verlangt"] = "Only if the connector requires user/password instead of a certificate",
        ["Passwort"] = "Password",
        ["SMC-B, HBA und eGK – PIN-Zustand, Zertifikate und Aktionen."] = "SMC-B, HBA and eGK – PIN state, certificates and actions.",
        ["Schaltet Abruf und Anzeige des Konnektors ein."] = "Turns connector queries and display on.",
        ["Tage"] = "days",
        ["Terminals"] = "Terminals",
        ["Verhalten"] = "Behavior",
        ["Warnung ab"] = "Warn from",
        ["Werte aus der Konnektor-Administration. Das Client-Zertifikat (.p12) wird im Konnektor für dieses Clientsystem erzeugt bzw. hinterlegt."] = "Values from the connector administration. The client certificate (.p12) is generated or stored in the connector for this client system.",
        ["Wie in der Konnektor-Administration hinterlegt"] = "As configured in the connector administration",
        ["Wie oft abgefragt wird und was die App im Hintergrund tut."] = "How often to query and what the app does in the background.",
        ["Zugang"] = "Access",
        ["Zugang und Aufrufkontext"] = "Access and call context",
        ["Zustand, gesteckte Karte und Eckdaten des Konnektors auf einen Blick."] = "Status, inserted card and key data of the connector at a glance.",
        ["Übertragung"] = "Transport",
        ["Bericht"] = "Report",
        ["Aktualisieren"] = "Refresh",
        ["VPN SIS"] = "VPN SIS",
        ["Zertifikatswarnung ab"] = "Certificate warning from",

        ["Im Hintergrund überwachen (Toasts)"] = "Monitor in background (toasts)",
        // Die XAML-Fassung laesst "statt nur Pollen" weg – ohne diese Zeile stand der Kasten
        // im Englischen deutsch da, weil die Uebersetzung nach dem vollen Text sucht.
        ["Ereignis-Abos (Karte rein/raus sofort)"] = "Event subscriptions (card inserted/removed instantly)",
        ["Karte"] = "Card",
        ["Ereignis-Abos"] = "Event subscriptions",
        ["Was der Konnektor derzeit an diese App meldet. Leere Liste heißt: es wird nur gepollt."] = "What the connector currently reports to this app. An empty list means: polling only.",
        ["Abos dieser App kündigen"] = "Cancel this app's subscriptions",
        ["Entfernt alle Einträge, die auf diesem Rechner zeigen. Hilft, wenn derselbe Lauscher nach Fehlversuchen mehrfach steht."] = "Removes all entries pointing at this machine. Useful when the same listener keeps being registered after failed attempts.",
        ["Die App lauscht auf einem lokalen TCP-Port. Schlägt das Abo fehl, wird automatisch weiter gepollt."] = "The app listens on a local TCP port. If the subscription fails, polling continues automatically.",
        ["Speichern & verbinden"] = "Save & connect",
        ["Nur testen"] = "Test only",
        ["Karten"] = "Cards",
        ["Kartenterminals"] = "Card terminals",
        ["Dienstverzeichnis (connector.sds)"] = "Service directory (connector.sds)",
        ["Protokoll"] = "Log",

        // 3.1: Konnektor-Verlauf, Benachrichtigungen, Zertifikate
        ["Verlauf"] = "History",
        ["Konnektor-Verlauf (14 Tage)"] = "Connector history (14 days)",
        ["Erreichbarkeit, VPN zur TI und zum SIS sowie gesteckte Karten – lokal aufgezeichnet bei jedem Abruf. Kachel anklicken für die Stunden."] = "Reachability, VPN to TI and SIS and inserted cards – recorded locally on every poll. Click a tile for the hours.",
        ["Ablauf von SMC-B, HBA und gSMC-KT (Kartenterminal) sowie des Clientsystem-Zertifikats. Warnstufen: 90, 30 und 7 Tage vor Ablauf."] = "Expiry of SMC-B, HBA and gSMC-KT (card terminal) plus the client system certificate. Warning levels: 90, 30 and 7 days before expiry.",
        ["1883, mit TLS meist 8883"] = "1883, usually 8883 with TLS",
        ["Adresse"] = "Address",
        ["Benutzer"] = "User",
        ["Benutzer-ID (für HBA)"] = "User ID (for HBA)",
        ["Ein Home-Assistant-Benutzer oder ein Benutzer des Mosquitto-Add-ons"] = "A Home Assistant user or a user of the Mosquitto add-on",
        ["Entitäten"] = "Entities",
        ["Frei wählbar (z. B. Kürzel des Arztes). Nötig, wenn der Konnektor bei HBA-Abfragen Fehler 4003 meldet."] = "Freely chosen (e.g. the doctor's initials). Needed if the connector reports error 4003 for HBA requests.",
        ["Frei wählbare Kennung des Benutzers, z. B. das Kürzel des HBA-Inhabers. Wird nicht im Konnektor angelegt."] = "Freely chosen user identifier, e.g. the HBA holder's initials. Not created in the connector.",
        ["Gesteckte Karte"] = "Inserted card",
        ["Home Assistant"] = "Home Assistant",
        ["Home Assistant → Profil → Sicherheit → Langlebige Zugriffstoken. Leer lassen, um das gespeicherte zu behalten."] = "Home Assistant → Profile → Security → Long-lived access tokens. Leave empty to keep the stored one.",
        ["Hostname oder IP des Brokers, z. B. homeassistant.local (Mosquitto-Add-on)"] = "Host name or IP of the broker, e.g. homeassistant.local (Mosquitto add-on)",
        ["Je Balken eine Stunde – grün in Ordnung, gelb zeitweise, rot gestört."] = "One bar per hour – green fine, yellow partly, red down.",
        ["Letzte 24 Stunden"] = "Last 24 hours",
        ["Long-Lived Access Token"] = "Long-lived access token",
        ["MQTT (empfohlen)"] = "MQTT (recommended)",
        ["MQTT-Broker"] = "MQTT broker",
        ["Name der Praxis"] = "Practice name",
        ["Noch nichts gesendet."] = "Nothing sent yet.",
        ["Port"] = "Port",
        ["REST-API"] = "REST API",
        ["Schickt nach jedem Abruf Erreichbarkeit, VPN TI/SIS, Live-Ereignisse, Karten, Terminals und die Restlaufzeit von SMC-B, HBA, gSMC-KT und Clientsystem-Zertifikat als Sensoren an Home Assistant."] = "After every poll, sends reachability, VPN TI/SIS, live events, cards, terminals and the remaining validity of SMC-B, HBA, gSMC-KT and client system certificate to Home Assistant as sensors.",
        ["TLS"] = "TLS",
        ["Unterscheidet mehrere Konnektoren in Home Assistant. Leer: Inhaber der SMC-B."] = "Distinguishes several connectors in Home Assistant. Empty: holder of the SMC-B.",
        ["Verbindung testen"] = "Test connection",
        ["erreichbar"] = "reachable",
        ["z. B. http://homeassistant.local:8123 oder https://…ui.nabu.casa"] = "e.g. http://homeassistant.local:8123 or https://…ui.nabu.casa",
        ["Konnektor-Benachrichtigungen"] = "Connector notifications",
        ["Zertifikatsablauf melden (90, 30 und 7 Tage vorher)"] = "Notify certificate expiry (90, 30 and 7 days before)",
        ["PIN-Status melden (SMC-B nicht freigeschaltet, PIN gesperrt, letzter Versuch)"] = "Notify PIN status (SMC-B not unlocked, PIN blocked, last attempt)",
        ["Toasts bei Ereignissen"] = "Toasts for events",
        ["Karte entfernt"] = "Card removed",
        ["Karte gesteckt"] = "Card inserted",
        ["Terminal getrennt"] = "Terminal disconnected",
        ["Terminal verbunden"] = "Terminal connected",
        ["Karten:"] = "Cards:",
        ["Verlauf lokal speichern (14 Tage)"] = "Store history locally (14 days)",
        // TI-Monitor (eigenstaendige Konnektor-App)
        ["Die App liest den Konnektor nur aus und verändert an ihm nichts. Angaben ohne Gewähr."] = "The app only reads the connector and never changes it. No warranty.",
        ["Projektseite öffnen"] = "Open project page",
        ["• Konnektor-Status als Ampel im Infobereich (Systemtray)"] = "• Connector status as a traffic light in the notification area (system tray)",
        ["• VPN TI/SIS, Karten, Terminals, PIN-Status und Zertifikatsabläufe"] = "• VPN TI/SIS, cards, terminals, PIN status and certificate expiry",
        ["• Live-Ereignisse (CETP) und Windows-Toasts"] = "• Live events (CETP) and Windows toasts",
        ["• Home Assistant per MQTT-Discovery (je Praxis ein Gerät)"] = "• Home Assistant via MQTT discovery (one device per practice)",
        ["• 14-Tage-Verlauf, Autostart, Updates, Dunkelmodus"] = "• 14-day history, autostart, updates, dark mode",
        ["Das automatische Update konnte nicht abgeschlossen werden. Die bisherige Version wurde wieder gestartet. Details stehen in %AppData%\\TIMonitor\\update-install.log."] = "The automatic update could not be completed. The previous version was restarted. Details are in %AppData%\\TIMonitor\\update-install.log.",
        ["Konnektor-Überwachung aktiv"] = "Connector monitoring active",
        ["Windows-Toasts zu Konnektor, Karten und Updates (Tray-Symbol bleibt unverändert)"] = "Windows toasts for connector, cards and updates (tray icon is unaffected)",
        ["Überwachung, Ereignisse und Verlauf. Zugangsdaten und Home Assistant im Konnektor-Fenster."] = "Monitoring, events and history. Credentials and Home Assistant are in the connector window.",
        ["Prüfe auf neue Version …"] = "Checking for a new version …",
        ["Allgemein, Benachrichtigungen, Konnektor und Updates"] = "General, notifications, connector and updates",
        ["Allgemein"] = "General",
        ["Einstellungen öffnen"] = "Open settings",
        ["Zertifikat hinzufügen"] = "Add certificate",
        ["Weiteres Clientsystem-Zertifikat (.cer, .crt, .pem oder .p12) zur Ablaufüberwachung hinzufügen – z. B. von anderen Arbeitsplätzen oder dem Praxisverwaltungssystem"] = "Add another client system certificate (.cer, .crt, .pem or .p12) to expiry monitoring – e.g. from other workstations or the practice management system",
        ["Ablauf von Konnektor (gSMC-K), SMC-B, HBA, gSMC-KT und Clientsystem-Zertifikaten. Warnstufen: 90, 30 und 7 Tage vor Ablauf."] = "Expiry of connector (gSMC-K), SMC-B, HBA, gSMC-KT and client system certificates. Warning levels: 90, 30 and 7 days before expiry.",
        ["Hell- oder Dunkelmodus"] = "Light or dark mode",
        ["Hell- oder Dunkelmodus umschalten"] = "Switch light or dark mode",
        ["Jetzt abfragen"] = "Query now",
        ["Konnektor-Bereiche"] = "Connector sections",
        ["An Home Assistant senden"] = "Send to Home Assistant",
        ["Home Assistant testen"] = "Test Home Assistant",
        ["Senden alle"] = "Send every",
        ["Minuten"] = "minutes",
        ["0 = mit jedem Abruf des Konnektors"] = "0 = with every connector poll",
        ["Minuten zwischen zwei Sendungen an Home Assistant. 0 = mit jedem Abruf des Konnektors."] = "Minutes between two transmissions to Home Assistant. 0 = with every connector poll.",
        ["Änderungen sofort senden"] = "Send changes immediately",
        ["Ändert sich ein Zustand (VPN, Karte, Status …), wird sofort gesendet statt bis zum nächsten Takt zu warten."] = "When a state changes (VPN, card, status …), send right away instead of waiting for the next interval.",
        ["Nur bei eigenem Takt: VPN, Karten oder Status sofort melden"] = "Only with an own interval: report VPN, cards or status right away",
        ["Schickt Erreichbarkeit, VPN TI/SIS, Live-Ereignisse, Karten, Terminals und die Restlaufzeiten der Zertifikate als Sensoren an Home Assistant – mit jedem Abruf oder in einem eigenen Takt."] = "Sends reachability, VPN TI/SIS, live events, cards, terminals and the remaining validity of certificates as sensors to Home Assistant – with every poll or on its own interval.",
        ["Beim Autostart warten"] = "Wait on autostart",
        ["Sekunden"] = "seconds",
        ["Sekunden bis zur ersten Abfrage nach dem Windows-Start (0–600). Verhindert Fehlalarme, solange das Netzwerk noch nicht bereit ist."] = "Seconds until the first poll after Windows starts (0–600). Prevents false alarms while the network is not ready yet.",
        ["Danach wartet die App bei Bedarf noch bis zu 2 Minuten auf das Netzwerk. Gilt nicht beim Start von Hand."] = "After that, the app waits up to 2 more minutes for the network if needed. Does not apply when started manually.",
    };

    /// <summary>
    /// Exact catalog lookup only for UI chrome. Never substring-replaces free-form or
    /// API text (avoids corrupting words like <c>davon</c> via key <c>von</c>).
    /// </summary>
    public static string Translate(string? value, CultureInfo? culture = null)
    {
        if (string.IsNullOrEmpty(value) || (culture is null ? IsGerman : IsGermanCulture(culture)))
            return value ?? string.Empty;
        return English.TryGetValue(value, out var translated) ? translated : value;
    }

    /// <summary>
    /// Known update/error prefixes that may be followed by a dynamic exception suffix.
    /// Leading-prefix only — never mid-string replace.
    /// </summary>
    private static readonly string[] DynamicMessagePrefixes =
    [
        "Update-Prüfung fehlgeschlagen:",
        "Prüfsumme konnte nicht geprüft werden:",
        "Download oder Start fehlgeschlagen:",
        "Authenticode-Prüfung fehlgeschlagen:",
        "Unerwarteter Fehler:"
    ];

    /// <summary>
    /// Exact match, or translate a known leading update/error prefix and keep the suffix.
    /// Use for updater messages — not for API/incident prose.
    /// </summary>
    public static string TranslateMessage(string? value, CultureInfo? culture = null)
    {
        if (string.IsNullOrEmpty(value) || (culture is null ? IsGerman : IsGermanCulture(culture)))
            return value ?? string.Empty;
        if (English.TryGetValue(value, out var exact))
            return exact;

        foreach (var prefix in DynamicMessagePrefixes.OrderByDescending(p => p.Length))
        {
            if (value.StartsWith(prefix, StringComparison.Ordinal))
                return Translate(prefix, culture) + value[prefix.Length..];
        }

        return value;
    }

    public static void Apply(Window window)
    {
        if (window is null || IsGerman)
            return;
        window.Title = Translate(window.Title);
        ApplyElement(window);
    }

    private static void ApplyElement(DependencyObject element)
    {
        // A TextBlock with inline content can contain hyperlinks or dynamic Runs (for
        // example, the footer's clickable R.C. and version number). Assigning Text
        // would clear those inlines, so translate only plain TextBlocks.
        if (element is TextBlock textBlock && textBlock.Inlines.Count == 0)
            textBlock.Text = Translate(textBlock.Text);
        // Uebersetzt wird nur, was ein Text ist. Ein Content oder Header, der ein untergeordneter
        // Teil ist – eine Knopf mit Bild und Text, eine Klappe mit ueberschrift – wird beim
        // Durchlaufen der Kindkinder ohnehin richtig erwischt. Ihn ueber ToString() zurueckzu-
        // schreiben, waere schlimmer als nichts tun: aus dem StackPanel wird der String
        // "System.Windows.Controls.StackPanel", das Bild samt Beschriftung ist damit weg. Genau
        // das war der Fall, als die Kopfknopfe des Konnektor-Fensters von reiner Beschriftung auf
        // Vektor-Zeichen mit Text umgestellt wurden. Im Deutschen faellt es nicht auf, dort
        // fuehrt der fruehen Ausstieg zu keiner Zuweisung.
        if (element is System.Windows.Controls.Label label && label.Content is string labelText) label.Content = Translate(labelText);
        if (element is System.Windows.Controls.Button button && button.Content is string buttonContent) button.Content = Translate(buttonContent);
        if (element is System.Windows.Controls.CheckBox checkBox && checkBox.Content is string checkContent) checkBox.Content = Translate(checkContent);
        if (element is System.Windows.Controls.RadioButton radioButton && radioButton.Content is string radioContent) radioButton.Content = Translate(radioContent);
        if (element is HeaderedContentControl headered && headered.Header is string headerText) headered.Header = Translate(headerText);
        if (element is TabItem tab && tab.Header is string tabHeader) tab.Header = Translate(tabHeader);
        if (element is System.Windows.Controls.MenuItem menu && menu.Header is string menuHeader) menu.Header = Translate(menuHeader);
        if (element is FrameworkElement fe && fe.ToolTip is string tip) fe.ToolTip = Translate(tip);

        foreach (var child in LogicalTreeHelper.GetChildren(element))
            if (child is DependencyObject dependencyObject)
                ApplyElement(dependencyObject);
    }
}
