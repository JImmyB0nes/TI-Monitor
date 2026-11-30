<p align="center">
  <img src="docs/assets/app-icon.png" alt="TI-Monitor" width="112">
</p>

<h1 align="center">TI-Monitor</h1>

<p align="center">
  Der Leitstand für den TI-Konnektor deiner Praxis – im Windows-Tray.<br>
  <strong>Konnektor, VPN, Karten und Zertifikate live im Blick</strong>, mit Toasts und per MQTT in Home Assistant.
</p>

<p align="center">
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest"><img src="https://img.shields.io/github/v/release/JImmyB0nes/TI-Monitor?style=flat-square&label=Release" alt="Release"></a>
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078d4?style=flat-square" alt="Windows 10 | 11 x64"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/Lizenz-MIT-6f42c1?style=flat-square" alt="Lizenz MIT"></a>
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor"><img src="https://img.shields.io/badge/.NET%2010-self--contained-512bd9?style=flat-square" alt=".NET 10"></a>
  <a href="https://github.com/JImmyB0nes/TI-Monitor/releases"><img src="https://img.shields.io/github/downloads/JImmyB0nes/TI-Monitor/total?label=release%20downloads&labelColor=555&color=%2384b91e" alt="release downloads"></a>
  <img src="https://komarev.com/ghpvc/?username=JImmyB0nes&repo=TI-Monitor&label=README%20views&color=007ec6&style=flat" alt="README views">
</p>

<p align="center">
  <a href="#so-sieht-es-aus">Ansicht</a> ·
  <a href="#funktionen">Funktionen</a> ·
  <a href="#schnellstart">Schnellstart</a> ·
  <a href="#konnektor-einrichten">Konnektor</a> ·
  <a href="#home-assistant">Home Assistant</a> ·
  <a href="#zertifikate">Zertifikate</a> ·
  <a href="#sicherheit">Sicherheit</a> ·
  <a href="#entwicklung">Entwicklung</a>
</p>

> [!IMPORTANT]
> Die App **liest den Konnektor ausschließlich aus**: keine Kartenfreigabe, keine PIN-Änderung, keine Signatur.

---

## So sieht es aus

<p align="center">
  <img src="docs/assets/uebersicht-dunkel.png" alt="Konnektor-Fenster im Dunkelmodus: Kopfzeile mit Bereichen, Zustand mit Kennzahlen, Verlauf der letzten 24 Stunden und Hinweise" width="100%">
</p>

<table>
  <tr>
    <td width="50%"><img src="docs/assets/uebersicht-hell.png" alt="Übersicht im Hellmodus" width="100%"></td>
    <td width="50%"><img src="docs/assets/zertifikate-dunkel.png" alt="Zertifikate als Liste nach Ablauf sortiert" width="100%"></td>
  </tr>
  <tr>
    <td><b>Hell und dunkel</b><br><sub>Umschalten per Mond/Sonne oben rechts oder unter Einstellungen → Allgemein.</sub></td>
    <td><b>Zertifikate</b><br><sub>Konnektor (gSMC-K), SMC-B, HBA, gSMC-KT und Clientsysteme – nach Ablauf sortiert, mit Warnfarbe.</sub></td>
  </tr>
  <tr>
    <td><img src="docs/assets/karten-hell.png" alt="Karten mit Detailansicht und PIN-Status" width="100%"></td>
    <td><img src="docs/assets/einstellungen-dunkel.png" alt="Einstellungen mit Reitern" width="100%"></td>
  </tr>
  <tr>
    <td><b>Karten</b><br><sub>Gesteckte Karten mit PIN-Status, Eigenschaften und Zertifikaten – nur lesend.</sub></td>
    <td><b>Einstellungen</b><br><sub>Reiter für Allgemein, Benachrichtigungen, Konnektor und Updates.</sub></td>
  </tr>
</table>

<p align="center">
  <img src="docs/assets/tray-menue.png" alt="Tray-Menü mit Symbolen" width="300"><br>
  <sub>Tray-Menü · alle Bilder sind Vorschauen mit Demodaten</sub>
</p>

## Funktionen

| | |
| :-- | :-- |
| 🛡️ | **Tray-Ampel** – grün alles in Ordnung, amber Hinweis, rot Störung oder nicht erreichbar, grau nicht eingerichtet bzw. Abfrage läuft |
| 🖥️ | **Leitstand-Fenster** – Bereiche als Reiter, Zustand mit Kennzahlen (Erreichbar, VPN TI/SIS, Live-Ereignisse, Karten, Terminals), 24-Stunden-Verlauf und Hinweise auf einen Blick |
| 🔌 | **Vollständige Konnektor-Sicht** – SDS, Betriebsfehler, Kartenterminals, Karten, PIN-Status, Zertifikate, Uhrzeitabweichung |
| ⚡ | **Live-Ereignisse** – per CETP-Abo kommt „Karte gesteckt/gezogen“ und „Terminal verbunden/getrennt“ sofort statt erst beim nächsten Abruf |
| 🔔 | **Windows-Toasts** – Konnektor nicht erreichbar, VPN offline, SMC-B nicht freigeschaltet, PIN gesperrt, Zertifikatsablauf 90/30/7 Tage; Hinweise im Fenster lassen sich per ✕ ausblenden |
| 🏠 | **Home Assistant** – MQTT-Discovery mit einem Gerät je Praxis, festen Sensoren und *Last Will* („nicht verfügbar“, wenn der PC aus ist) |
| 🧩 | **Dashboard-Karten** – **TI-Monitor** für eine Praxis und **TI-Monitor Praxen** als Liste, per [HACS](#home-assistant) installierbar |
| 📜 | **Zertifikate** – inklusive Konnektor-Laufzeit (gSMC-K) und weiterer Clientsystem-Zertifikate, die du selbst hinterlegst |
| 📈 | **14-Tage-Verlauf** – Erreichbarkeit, VPN, SMC-B und HBA als Tageskacheln mit Stundenansicht |
| 📅 | **Ablaufkalender** – alle Zertifikatstermine als `.ics` für Outlook, mit Erinnerungen |
| ⬇️ | **Updates** – Releases von diesem Forgejo, SHA-256-geprüft, optional still installiert |
| 🚀 | **Autostart** – startet bei der Anmeldung still im Tray; die Überwachung wartet einstellbar (Standard 45 s) und bei Bedarf aufs Netzwerk, damit es keine Fehlalarme gibt |
| 🌗 | **Hell & Dunkel, Deutsch & Englisch** |

**Bedienung:** Ein Linksklick aufs Tray-Symbol öffnet den Leitstand. Das Rechtsklick-Menü bietet
*Jetzt abfragen*, Updates, Einstellungen, Autostart, Benachrichtigungen und Beenden. Wer das Fenster
schließt, beendet die Überwachung nicht – sie läuft im Hintergrund weiter.

## Schnellstart

1. **Herunterladen:** [`TIMonitor-<Version>-Setup.exe`](https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest) – Windows 10 (ab 1809) oder 11, 64 Bit.
2. **Installieren:** ohne Administratorrechte nach `%LocalAppData%\Programs\TIMonitor`. Die .NET-Laufzeit ist im Installer enthalten.
3. **Verbinden:** Beim ersten Start öffnet sich der Bereich **Verbindung**. Adresse, Clientzertifikat und Aufrufkontext eintragen, **Speichern & verbinden** – siehe [Konnektor einrichten](#konnektor-einrichten).
4. **Optional Home Assistant:** Broker und Praxisname eintragen – siehe [Home Assistant](#home-assistant).

Ab dann meldet sich die App von selbst.

## Konnektor einrichten

1. **Adresse** – IP oder Hostname, optional mit Port (`192.168.1.10`, `10.0.0.5:8443`). TLS (https) bleibt in der Regel an.
2. **Clientzertifikat** – `.p12`/`.pfx` des Clientsystems samt Passwort. Das Clientsystem muss in der Konnektor-Administration hinterlegt sein.
3. **Aufrufkontext** aus dem Infomodell – **Mandant-ID**, **Clientsystem-ID**, **Arbeitsplatz-ID**; die **Benutzer-ID** nur, wenn HBA-Zugriffe mit `4003 Keine User-ID angegeben` scheitern.
4. **Freigaben im Infomodell** – der Arbeitsplatz muss EventService, CardService und CertificateService nutzen dürfen.
5. **Fingerprint prüfen** – beim ersten TLS-Handshake zeigt die App den SHA-256-Fingerprint. Mit der Konnektor-Administration vergleichen und erst dann vertrauen. Ändert sich das Zertifikat später, warnt die App ausdrücklich davor.
6. **Ereignis-Abos** (optional) – die App lauscht ab TCP-Port **48150**. Die Windows-Firewall muss eingehende Verbindungen vom Konnektor erlauben. Ohne Abo fragt die App im Intervall ab, standardmäßig alle 5 Minuten.

Diagnose-Protokoll und **Bericht** erzeugen Texte ohne Passwörter.

### Was die App ausliest

| Bereich | Quelle | Inhalt |
| --- | --- | --- |
| Konnektor | `connector.sds` | Hersteller, Produkt, Firmware/Hardware, Dienste und Versionen, TLS-Pflicht |
| Betriebszustand | `EventService.GetResourceInformation` | VPN TI und VPN SIS, aktive Fehlerzustände (`EC_*`) |
| Kartenterminals | `EventService.GetCardTerminals` | Name, CtId, IP, MAC, Slots, verbunden ja/nein |
| Karten | `EventService.GetCards` | SMC-B, HBA, eGK, gSMC-KT: Inhaber, ICCSN, Slot, Ablaufdatum |
| PIN-Status | `CardService.GetPinStatus` | verifiziert, Transport-PIN, gesperrt, Restversuche – nur lesen |
| Zertifikate | `CertificateService.ReadCardCertificate` / `VerifyCertificate` | C.AUT, C.ENC, C.SIG, C.QES: Ablauf, Aussteller, Telematik-ID; OCSP auf Knopfdruck |
| Konnektor-Zertifikat | TLS-Handshake (gSMC-K) | Ablaufdatum = Laufzeitende des Konnektors (nur bei HTTPS) |
| Uhrzeit | HTTP-`Date`-Header | Abweichung der Konnektor-Uhr gegenüber dem PC |
| Live-Ereignisse | EventService-Abo + CETP | `CARD/INSERTED`, `CARD/REMOVED`, `CT/CONNECTED`, `CT/DISCONNECTED`, `CERT/CARD/STATUS` |

Versichertendaten der eGK (`ReadVSD`) werden nicht gelesen.

## Zertifikate

Der Bereich **Zertifikate** zeigt alle Abläufe als Liste, das dringendste oben:

- **Konnektor (gSMC-K)** – das TLS-Zertifikat des Konnektors. Sein Ablauf ist das Laufzeitende des Konnektors; rechtzeitig Laufzeitverlängerung oder Tausch beauftragen.
- **SMC-B, HBA, gSMC-KT** – aus den gesteckten Karten.
- **Clientsystem der App** – das P12, mit dem sich TI-Monitor anmeldet.
- **Weitere Clientsysteme** – über **Zertifikat hinzufügen** als `.cer`/`.crt`/`.pem` (ohne Passwort) oder `.p12`/`.pfx` (Passwort nur zum einmaligen Lesen), etwa von anderen Arbeitsplätzen oder dem Praxisverwaltungssystem. Der Konnektor selbst gibt diese über keine Schnittstelle heraus. Gespeichert werden nur Name, Inhaber, Ablauf und Fingerprint; entfernen über das ✕ in der Zeile.

Für alle gilt dasselbe: Warnung mit Toast bei 90, 30 und 7 Tagen und bei Ablauf, Eintrag im Ablaufkalender
und ein Sensor in Home Assistant.

## Home Assistant

Diese App liefert die Sensoren. Die dazugehörigen Dashboard-Karten liegen im Repo
[TI-Monitor-Card](https://github.com/JImmyB0nes/TI-Monitor-Card) und werden dort auch aktualisiert.

<p align="center">
  <a href="https://my.home-assistant.io/redirect/hacs_repository/?owner=JImmyB0nes&repository=TI-Monitor-Card&category=plugin"><img src="https://my.home-assistant.io/badges/hacs_repository.svg" alt="Dashboard-Karten in Home Assistant hinzufügen"></a>
</p>

<p align="center">
  <img src="docs/assets/karte-praxen-dunkel.png" alt="Karte TI-Monitor Praxen im Dunkelmodus: vier Praxen, die schlechteste zuerst, mit TI, SIS, SMC-B und dem nächsten Zertifikat" width="720"><br>
  <sub><b>TI-Monitor Praxen</b> · alle Praxen in einer Liste, die schlechteste zuerst</sub>
</p>

<p align="center">
  <img src="docs/assets/karte-uebersicht-dunkel.png" alt="Karte TI-Monitor im Dunkelmodus für eine Praxis: Konnektor, VPN, Karten, Terminals, SMC-B-PIN, Zertifikate und System" width="400"><br>
  <sub><b>TI-Monitor</b> · eine Praxis. In den Einstellungen setzt du einen Haken je Entität.</sub>
</p>

Einrichtung, Hellmodus und die Einstellungen beider Karten stehen in der
[Karte-Anleitung](https://github.com/JImmyB0nes/TI-Monitor-Card).

<p align="center">
  <img src="docs/assets/home-assistant-dashboard.png" alt="Home-Assistant-Dashboard mit den Sensoren von TI-Monitor: Konnektor, VPN TI/SIS, Betriebsfehler, Karten, Terminals, SMC-B-PIN, Zertifikatsabläufe und Kartenstatus" width="360"><br>
  <sub>Dieselben Werte auch als einzelne Sensoren (Namen geändert)</sub>
</p>

Voraussetzung ist ein MQTT-Broker (z. B. das Mosquitto-Add-on) mit eingebundener MQTT-Integration.
Einrichten unter **Verbindung → Home Assistant**:

1. **An Home Assistant senden** einschalten – Transport **MQTT** ist voreingestellt.
2. Broker, Port (1883, mit TLS 8883), Benutzer und Passwort eintragen, **Verbindung testen**.
3. **Name der Praxis** vergeben. Er bildet das Kürzel der Entitäten; leer gilt der Inhaber der SMC-B.
4. **Senden alle … Minuten** festlegen (gilt für MQTT und REST). `0` sendet mit jedem Abruf des Konnektors. Ein eigener Takt sendet unabhängig davon, auch zwischen zwei Abrufen mit dem letzten Stand. Mit **Änderungen sofort senden** gehen Zustandswechsel (VPN, Karte, Status …) trotzdem gleich raus.
5. **Speichern & verbinden**.

Jede Praxis erscheint als eigenes Gerät; Hersteller, Modell und Firmware kommen aus dem Konnektor.
Den aktuellen Stand (z. B. „MQTT: 31 Sensoren · 14:02“) zeigt die Fußzeile des Leitstands.

| Entität | Inhalt |
| --- | --- |
| `binary_sensor.timonitor_<praxis>_erreichbar` | Konnektor erreichbar (`connectivity`) |
| `binary_sensor.timonitor_<praxis>_vpn_ti` / `_vpn_sis` | VPN TI / VPN SIS online |
| `binary_sensor.timonitor_<praxis>_live_ereignisse` | Ereignis-Abo aktiv |
| `binary_sensor.timonitor_<praxis>_smcb_gesteckt` | SMC-B steckt |
| `sensor.timonitor_<praxis>_status` | `ok`, `warnung`, `stoerung`, `nicht_erreichbar`, `abfrage_abgelehnt` |
| `sensor.timonitor_<praxis>_karten` / `_terminals` / `_betriebsfehler` | gesteckte Karten, verbundene Terminals, aktive Fehler |
| `sensor.timonitor_<praxis>_smcb_pin` | PIN-Zustand der SMC-B (Attribute `verifiziert`, `versuche_uebrig`) |
| `sensor.timonitor_<praxis>_smcb_<iccsn>_ablauf` | Resttage SMC-B (Attribute `gueltig_bis`, `inhaber`, `terminal`, `iccsn`) |
| `sensor.timonitor_<praxis>_hba_<iccsn>_ablauf` | Resttage HBA |
| `sensor.timonitor_<praxis>_smckt_<iccsn>_ablauf` | Resttage gSMC-KT des Kartenterminals |
| `sensor.timonitor_<praxis>_konnektor_ablauf` | Resttage des Konnektor-Zertifikats (gSMC-K) |
| `sensor.timonitor_<praxis>_clientsystem_ablauf` | Resttage Clientsystem-Zertifikat der App |
| `sensor.timonitor_<praxis>_clientsystem_<id>_ablauf` | Resttage weiterer Clientsystem-Zertifikate (`<id>` = Anfang des Fingerprints) |
| `sensor.timonitor_<praxis>_firmware` | Firmware des Konnektors (Attribute `hersteller`, `produkt`, `produktcode`, `produkttyp`, `produkttyp_version`, `hardware`) |
| `sensor.timonitor_<praxis>_letzter_abruf` | Zeitpunkt des letzten Abrufs |
| `sensor.timonitor_<praxis>_app_lebenszeichen` | letzte Meldung der App (Attribute `rechner`, `version`) |

`<iccsn>` sind die letzten sechs Stellen der Kartennummer. Topics liegen unter `timonitor/<praxis>/…`,
die Discovery unter `homeassistant/…`.

- PC aus oder App beendet: Per *Last Will* werden alle Sensoren der Praxis **nicht verfügbar**.
- Mehrere PCs derselben Praxis unter gleichem Namen halten die Praxis erreichbar, solange einer läuft.
- Karten, die gezogen wurden, während die App nicht lief, räumt sie beim nächsten Verbinden aus Home Assistant.

Beispiel-Automation für ablaufende Zertifikate:

```yaml
trigger:
  - platform: numeric_state
    entity_id:
      - sensor.timonitor_praxis_muster_smcb_083818_ablauf
      - sensor.timonitor_praxis_muster_konnektor_ablauf
    below: 60
action:
  - service: notify.notify
    data:
      message: "{{ state_attr(trigger.entity_id, 'friendly_name') }}: noch {{ trigger.to_state.state }} Tage"
```

Ohne Broker geht es auch über die **REST-API** von Home Assistant (Adresse und langlebiges Zugriffstoken).

## Sicherheit

- Die Konnektor-Anbindung bleibt im **lokalen Netz**.
- Passwörter liegen DPAPI-verschlüsselt in `settings.json`; nur der angemeldete Windows-Benutzer kann sie lesen.
- Der private Schlüssel der P12 bleibt im Speicher und wird nirgends abgelegt.
- Das Konnektor-Zertifikat wird nach Bestätigung per SHA-256 gepinnt; ein geändertes Zertifikat löst eine deutliche Warnung aus.
- Der Ereignis-Listener nimmt nur Verbindungen der Konnektor-Adresse an und verwirft Klartext, wenn der Konnektor TLS vorschreibt.
- Updates kommen nur per HTTPS von `git.jimmybones.de` und werden gegen `checksums.txt` (SHA-256) geprüft.

Gespeichert wird lokal unter `%AppData%\TIMonitor\`:

| Datei | Inhalt |
| --- | --- |
| `settings.json` | Sprache, Darstellung, Autostart, Updates, Konnektor- und Home-Assistant-Zugang, weitere Zertifikate (nur Metadaten) |
| `connector-history.json` | Konnektor-Verlauf über 14 Tage (abschaltbar) |
| `connector-warnings.json` | bereits gemeldete Ablaufstufen und PIN-Zustände – verhindert doppelte Toasts |
| `error.log`, `update-install.log` | Fehler- und Update-Protokoll |

Ist eine dieser Dateien kurzzeitig gesperrt (z. B. durch einen Virenscanner), überschreibt die App
sie nicht mit Standardwerten; eine beschädigte Datei wird vorher als Kopie beiseitegelegt.

## Systemanforderungen

| | |
| --- | --- |
| Betriebssystem | Windows 10 ab 1809 oder Windows 11, 64 Bit (x64) |
| Laufzeit | im Installer enthalten (.NET 10 und Windows App SDK, self-contained) |
| Netz | LAN zum Konnektor, Zugang zum MQTT-Broker bzw. Home Assistant, HTTPS zu `git.jimmybones.de` für Updates |

## Entwicklung

Voraussetzungen: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), für den Installer
[Inno Setup 6](https://jrsoftware.org/isinfo.php), für Releases PowerShell 7.

```powershell
# nur bauen -> publish\TIMonitor.exe
.\Build.ps1

# bauen, Installer und checksums.txt -> installer-out\
.\Build.ps1 -Version 1.3.2 -Installer

# Tests
dotnet test tests\TIMonitor.Tests.csproj

# Release auf Forgejo: Tag, Build, Release, Installer und Prüfsumme
$env:FORGEJO_TOKEN = "<Zugriffstoken mit write:repository>"
.\Release.ps1 -Version 1.3.2 -Notes "Neue Version"
```

`Build.ps1` laeuft immer erst die Testsuite, bevor irgendetwas gebaut wird; mit `-SkipTests`
laesst sie sich fuer einen Express-Prueflauf uebergehen. `Release.ps1` ruft den Bau ohne diese
Angabe auf, veroeffentlicht also nur, wenn alle Tests gruen sind.

Die App fragt `…/api/v1/repos/jimmybones/TI-Monitor/releases/latest` ab. Installierbar ist ein
Release erst, wenn `TIMonitor-<Version>-Setup.exe` und `checksums.txt` angehängt sind.
Vorabversionen wie `1.2.0-beta.1` gehen nie automatisch an stabile Installationen.

**Vorschaubilder neu erzeugen:** `docs/tools/render-screenshots.py` baut das Leitstand-Fenster mit
Demodaten als HTML nach – Farben aus `ThemeService.cs`, Symbole aus `AppIcon.cs` – und rendert es
per Chromium:

```powershell
pip install playwright
python -m playwright install chromium
python docs/tools/render-screenshots.py docs/assets
```

## Lizenz

MIT – siehe [LICENSE](LICENSE).
