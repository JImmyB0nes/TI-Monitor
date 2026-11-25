<p align="center">
  <img src="docs/assets/app-icon-128.png" alt="TI-Monitor" width="144">
</p>

<h1 align="center">TI-Monitor</h1>

<p align="center">
  <strong>Den TI-Konnektor der Praxis im Windows-Tray überwachen und alles per MQTT an Home Assistant melden.</strong><br>
  <em>Tray-Ampel · Windows-Toasts · Home-Assistant-Discovery · Autostart · Updates</em>
</p>

<p align="center">
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest"><strong>Download</strong></a>
  ·
  <a href="#funktionen">Funktionen</a>
  ·
  <a href="#home-assistant-mqtt">Home Assistant</a>
  ·
  <a href="#einrichtung">Einrichtung</a>
  ·
  <a href="#sicherheit-und-datenschutz">Sicherheit</a>
  ·
  <a href="#entwicklung-und-release">Entwicklung</a>
</p>

> [!IMPORTANT]
> **Kein offizielles gematik-Produkt.** TI-Monitor ist eine unabhängige Community-App von Randy Carter (R.C.).
> Die App **liest den Konnektor nur aus**: Sie schaltet keine Karten frei, ändert keine PINs und signiert nichts.

TI-Monitor ist die eigenständige Konnektor-Überwachung aus dem [TI-Lage Monitor](https://git.jimmybones.de/jimmybones/TILageMonitor), ohne die gematik-Statusanzeige. Die App sitzt im Infobereich, fragt den lokalen Konnektor regelmäßig ab, empfängt Live-Ereignisse und meldet alle Werte als Geräte und Sensoren an Home Assistant.

<p align="center">
  <img src="docs/assets/konnektor-uebersicht-dark.png" alt="Konnektor-Fenster – Übersicht (Vorschau mit Demodaten)" width="820"><br>
  <sub>Konnektor-Fenster – Vorschau mit Demodaten</sub>
</p>

## Funktionen

| | Funktion | Nutzen |
| :--: | --- | --- |
| 🛡️ | **Tray-Ampel** | Grün (alles OK), Amber (Hinweis), Rot (Störung, nicht erreichbar), Grau (nicht eingerichtet bzw. Abfrage läuft) |
| 🔌 | **Konnektor-Überwachung** | SDS, VPN TI/SIS, Betriebsfehler, Kartenterminals, Karten, PIN-Status, Zertifikate, Uhrzeit-Abweichung |
| ⚡ | **Live-Ereignisse** | CETP-Abo: Karte gesteckt/gezogen, Terminal verbunden/getrennt, sofort statt erst beim nächsten Abruf |
| 🔔 | **Windows-Toasts** | Konnektor nicht erreichbar, VPN offline, SMC-B nicht freigeschaltet, PIN gesperrt, Zertifikatsablauf 90/30/7 Tage, Karten-/Terminal-Ereignisse |
| 🏠 | **Home Assistant per MQTT** | MQTT-Discovery: jede Praxis wird ein Gerät mit festen Sensoren, *Last Will* meldet „offline“ |
| 📈 | **14-Tage-Verlauf** | Erreichbarkeit, VPN TI/SIS, SMC-B und HBA als Tageskacheln mit Stundenansicht |
| 📅 | **Ablaufkalender** | Alle Zertifikatsabläufe als `.ics` für Outlook |
| ⬇️ | **Updates** | Prüft die Releases auf diesem Forgejo, SHA-256-Prüfung, optional stille Installation |
| 🚀 | **Autostart** | Startet bei der Anmeldung still im Tray (`--tray`) |
| 🎨 | **Oberfläche** | Hell-/Dunkelmodus, Deutsch/Englisch |

**Bedienung:** Ein Linksklick auf das Tray-Symbol öffnet das Konnektor-Fenster. Das Rechtsklick-Menü bietet „Jetzt abfragen“, Updates, Einstellungen, Autostart, Benachrichtigungen und Beenden. Wenn das Fenster geschlossen wird, läuft die Überwachung im Hintergrund weiter.

## Home Assistant (MQTT)

Voraussetzung ist ein MQTT-Broker (z. B. das Mosquitto-Add-on) mit der MQTT-Integration in Home Assistant. Im Konnektor-Fenster unter **Verbindung → Home Assistant**:

1. **An Home Assistant senden** einschalten, Transport **MQTT** ist voreingestellt.
2. Broker, Port (1883, mit TLS 8883), Benutzer und Passwort eintragen und **Verbindung testen**.
3. **Name der Praxis** vergeben. Daraus entsteht das Kürzel der Entitäten; leer bedeutet: Inhaber der SMC-B.
4. **Speichern & verbinden**.

Jede Praxis erscheint als eigenes Gerät. Hersteller, Modell und Firmware übernimmt die App aus dem Konnektor. Typische Entitäten:

| Entität | Inhalt |
| --- | --- |
| `binary_sensor.timonitor_<praxis>_erreichbar` | Konnektor erreichbar (`connectivity`) |
| `binary_sensor.timonitor_<praxis>_vpn_ti` / `_vpn_sis` | VPN TI / VPN SIS online |
| `binary_sensor.timonitor_<praxis>_live_ereignisse` | Ereignis-Abo aktiv |
| `binary_sensor.timonitor_<praxis>_smcb_gesteckt` | SMC-B steckt |
| `sensor.timonitor_<praxis>_status` | `ok`, `warnung`, `stoerung`, `nicht_erreichbar`, `abfrage_abgelehnt` |
| `sensor.timonitor_<praxis>_karten` / `_terminals` / `_betriebsfehler` | gesteckte Karten, verbundene Terminals, aktive Fehlerzustände |
| `sensor.timonitor_<praxis>_smcb_pin` | PIN-Zustand der SMC-B (Attribute `verifiziert`, `versuche_uebrig`) |
| `sensor.timonitor_<praxis>_smcb_<iccsn>_ablauf` | Resttage SMC-B (Attribute `gueltig_bis`, `inhaber`, `terminal`, `iccsn`) |
| `sensor.timonitor_<praxis>_hba_<iccsn>_ablauf` | Resttage HBA |
| `sensor.timonitor_<praxis>_smckt_<iccsn>_ablauf` | Resttage gSMC-KT des Kartenterminals |
| `sensor.timonitor_<praxis>_clientsystem_ablauf` | Resttage Clientsystem-Zertifikat |
| `sensor.timonitor_<praxis>_letzter_abruf` | Zeitpunkt des letzten Abrufs |
| `sensor.timonitor_<praxis>_app_lebenszeichen` | letzte Meldung der App (Attribute `rechner`, `version`) |

`<iccsn>` sind die letzten sechs Stellen der Kartennummer. MQTT-Topics liegen unter `timonitor/<praxis>/…`, die Discovery unter `homeassistant/…`.

- Ist der PC aus oder die App beendet, setzt der Broker per *Last Will* alle Sensoren der Praxis auf **nicht verfügbar**.
- Melden mehrere PCs derselben Praxis unter demselben Namen, bleibt die Praxis verfügbar, solange einer davon läuft.
- Karten, die gezogen wurden, während die App nicht lief, räumt sie beim nächsten Verbinden aus Home Assistant.

Beispiel-Automation für ablaufende Zertifikate:

```yaml
trigger:
  - platform: numeric_state
    entity_id:
      - sensor.timonitor_praxis_mueller_smcb_083818_ablauf
    below: 60
action:
  - service: notify.notify
    data:
      message: "{{ state_attr(trigger.entity_id, 'friendly_name') }}: noch {{ trigger.to_state.state }} Tage"
```

Alternativ zu MQTT steht weiterhin die **REST-API** von Home Assistant (Adresse und langlebiges Zugriffstoken) zur Wahl.

> [!NOTE]
> Wer bisher die Home-Assistant-Anbindung des TI-Lage Monitors genutzt hat: TI-Monitor verwendet das Präfix `timonitor` statt `tilage`. Beide Apps können parallel laufen, ohne sich in Home Assistant zu stören. Automationen müssen auf die neuen Entitäten umgestellt werden.

## Einrichtung

**Installation:** `TIMonitor-<Version>-Setup.exe` von den [Releases](https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest) herunterladen und ausführen. Die Installation erfolgt ohne Administratorrechte nach `%LocalAppData%\Programs\TIMonitor`. Beim ersten Start öffnet sich das Konnektor-Fenster direkt im Bereich **Verbindung**.

<details>
<summary><strong>Konnektor Schritt für Schritt</strong></summary>

1. **Adresse eintragen:** IP oder Hostname, optional mit Port (z. B. `192.168.1.10` oder `10.0.0.5:8443`). TLS (https) bleibt in der Regel eingeschaltet.
2. **Clientzertifikat:** die `.p12`/`.pfx`-Datei des Clientsystems und das Passwort. Das Zertifikat muss in der Konnektor-Administration für dieses Clientsystem hinterlegt sein.
3. **Aufrufkontext** aus dem Infomodell: **Mandant-ID**, **Clientsystem-ID**, **Arbeitsplatz-ID**, optional die **Benutzer-ID** (nötig, wenn HBA-Zugriffe mit `4003 Keine User-ID angegeben` scheitern).
4. **Freigaben im Infomodell:** Der Arbeitsplatz muss EventService, CardService und CertificateService nutzen dürfen.
5. **Speichern und verbinden.** Beim ersten TLS-Handshake erscheint der Fingerprint des Konnektors. Mit der Konnektor-Administration vergleichen und nur dann **vertrauen**.
6. **Ereignis-Abos** (optional): Die App lauscht ab TCP-Port **48150** auf Ereignisse. Die Windows-Firewall muss eingehende Verbindungen vom Konnektor auf diesen Port erlauben. Ohne Abo fragt die App im eingestellten Intervall ab (Standard 5 Minuten).

Das Diagnose-Protokoll und **Bericht kopieren** erzeugen einen Text **ohne Passwörter**.

</details>

### Was ausgelesen wird

| Bereich | Quelle | Inhalt |
| --- | --- | --- |
| Konnektor | `connector.sds` | Hersteller, Produkt, Firmware/Hardware, Dienste und Versionen, TLS-Pflicht |
| Betriebszustand | `EventService.GetResourceInformation` | VPN TI und VPN SIS, aktive Fehlerzustände (`EC_*`) |
| Kartenterminals | `EventService.GetCardTerminals` | Name, CtId, IP, MAC, Slots, verbunden ja/nein |
| Karten | `EventService.GetCards` | SMC-B, HBA, eGK, gSMC-KT: Inhaber, ICCSN, Slot, Ablaufdatum |
| PIN-Status | `CardService.GetPinStatus` | verifiziert, Transport-PIN, gesperrt, Restversuche (nur lesen) |
| Zertifikate | `CertificateService.ReadCardCertificate` / `VerifyCertificate` | C.AUT, C.ENC, C.SIG, C.QES: Ablauf, Aussteller, Telematik-ID; OCSP-Prüfung auf Knopfdruck |
| Uhrzeit | HTTP-`Date`-Header | Abweichung der Konnektor-Uhr gegenüber dem PC |
| Live-Ereignisse | EventService-Abo + CETP | `CARD/INSERTED`, `CARD/REMOVED`, `CT/CONNECTED`, `CT/DISCONNECTED`, `CERT/CARD/STATUS` |

Ein Auslesen der eGK-Versichertendaten (`ReadVSD`) findet nicht statt.

## Sicherheit und Datenschutz

- Die Konnektor-Anbindung bleibt im **lokalen Netz**. Passwörter liegen mit Windows-DPAPI (nur aktueller Benutzer) in `settings.json`.
- Der private Schlüssel der P12-Datei wird nur im Speicher gehalten.
- Das Konnektor-Zertifikat wird nach Bestätigung per SHA-256 gepinnt.
- Der CETP-Listener nimmt nur Verbindungen der Konnektor-Adresse an.
- Updates kommen nur per HTTPS von `git.jimmybones.de` und werden per SHA-256 (`checksums.txt`) geprüft.

Lokal unter `%AppData%\TIMonitor\`:

| Datei | Inhalt |
| --- | --- |
| `settings.json` | Sprache, Darstellung, Autostart, Updates, Konnektor- und Home-Assistant-Zugang (Passwörter DPAPI-verschlüsselt) |
| `connector-history.json` | Lokaler Konnektor-Verlauf (14 Tage, abschaltbar) |
| `connector-warnings.json` | Bereits gemeldete Ablaufstufen und PIN-Zustände (gegen doppelte Toasts) |
| `error.log`, `update-install.log` | Fehler- und Update-Protokoll |

## Systemanforderungen

| | |
| --- | --- |
| Betriebssystem | Windows 10 (ab 1809) oder Windows 11, 64-Bit (x64) |
| Laufzeit | Im Installer enthalten (.NET 10 und Windows App SDK, self-contained) |
| Netz | LAN-Zugang zum Konnektor; Zugang zum MQTT-Broker bzw. Home Assistant; HTTPS zu `git.jimmybones.de` für Updates |

## Entwicklung und Release

Voraussetzungen: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), für den Installer [Inno Setup 6](https://jrsoftware.org/isinfo.php), für Releases PowerShell 7.

```powershell
# Nur bauen (publish\TIMonitor.exe)
.\Build.ps1

# Bauen + Installer + checksums.txt (installer-out\)
.\Build.ps1 -Version 1.0.0 -Installer

# Tests
dotnet test tests\TIMonitor.Tests.csproj

# Release auf Forgejo: Tag setzen, bauen, Release anlegen, Installer und Prüfsumme hochladen
$env:FORGEJO_TOKEN = "<Zugriffstoken mit write:repository>"
.\Release.ps1 -Version 1.0.0 -Notes "Erste Version"
```

Die App fragt `…/api/v1/repos/jimmybones/TI-Monitor/releases/latest` ab. Ein Release ist erst dann installierbar, wenn `TIMonitor-<Version>-Setup.exe` und `checksums.txt` angehängt sind. Vorabversionen (`1.1.0-beta.1`) werden nicht automatisch an stabile Installationen verteilt.

## Lizenz

MIT – siehe [LICENSE](LICENSE).
