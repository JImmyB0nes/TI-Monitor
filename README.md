<p align="center">
  <img src="docs/assets/app-icon.png" alt="TI-Monitor" width="112">
</p>

<h1 align="center">TI-Monitor</h1>

<p align="center">
  Die Windows-Tray-App für den TI-Konnektor deiner Praxis.<br>
  <strong>Ampel statt Bauchgefühl</strong> — alles live überwacht, per MQTT bei Home Assistant.
</p>

<p align="center">
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest"><img src="https://img.shields.io/badge/Release-v1.1.0-2f855a?style=flat-square" alt="Release"></a>
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor"><img src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20x64-0078d4?style=flat-square" alt="Plattform"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-6f42c1?style=flat-square" alt="Lizenz"></a>
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor"><img src="https://img.shields.io/badge/.NET-Self--contained-512bd9?style=flat-square" alt=".NET"></a>
</p>

<p align="center">
  <a href="#schnellstart">Schnellstart</a> ·
  <a href="#so-sieht-es-aus">Ansicht</a> ·
  <a href="#home-assistant">Home Assistant</a> ·
  <a href="#konfiguriert-den-konnektor">Konnektor</a> ·
  <a href="#sicherheit">Sicherheit</a> ·
  <a href="#entwicklung">Entwicklung</a>
</p>

> [!IMPORTANT]
> **Kein offizielles gematik-Produkt.** TI-Monitor ist eine unabhängige Community-App von Randy Carter.
> Sie **liest den Konnektor ausschließlich aus** — keine Kartenfreigabe, keine PIN-Änderung, keine Signatur.

---

## Darum TI-Monitor

Eine Kartendiagnose, ein VPN, das still abbricht, ein Zertifikat, das übers Wochenende abläuft:
All das fällt in der Praxis meist erst auf, wenn es weh tut. TI-Monitor hängt unauffällig im
Infobereich, fragt den Konnektor regelmäßig ab, lauscht Live-Ereignisse und kippt alles in eine
Ampel, in Windows-Toasts und in Home Assistant.

| | |
| :-- | :-- |
| 🛡️ | **Tray-Ampel** — Grün = alles OK, Amber = Hinweis, Rot = Störung, Grau = nicht eingerichtet |
| 🔌 | **Vollständige Konnektor-Sicht** — SDS, VPN TI/SIS, Betriebsfehler, Terminals, Karten, PIN-Status, Zertifikate, Uhrzeitabweichung |
| ⚡ | **Live statt Polling** — CETP-Abo meldet Karte rein/raus und Terminal verbunden/trennt sofort |
| 🔔 | **Windows-Toasts** — VPN offline, SMC-B blockiert, PIN gesperrt, Zertifikatsablauf 90/30/7 Tage (Karten, Clientsysteme, Konnektor selbst) |
| 🏠 | **Home Assistant** — MQTT-Discovery, jedes Praxisgerät mit festen Sensoren, *Last Will* auf „offline" |
| 📈 | **14-Tage-Verlauf** — Erreichbarkeit, VPN, SMC-B und HBA als Tageskacheln mit Stundenansicht |
| 📅 | **Ablaufkalender** — alle Zertifikatstermine als `.ics` für Outlook |
| ⬇️ | **Eigene Updates** — Releases auf diesem Forgejo, SHA-256-geprüft, optional stille Installation |
| 🚀 | **Autostart** — läuft beim Anmelden still im Tray (`--tray`) |
| 🎨 | **Hell & Dunkel** — Oberfläche auf Deutsch und Englisch |

**So bedienst du es:** Linksklick aufs Tray-Symbol öffnet das Konnektor-Fenster, Rechtsklick bietet
*Jetzt abfragen*, Updates, Einstellungen, Autostart, Benachrichtigungen und Beenden. Fenster
schließen heißt nicht aufhören — die Überwachung läuft im Hintergrund weiter.

## So sieht es aus

<table>
  <tr>
    <td><img src="docs/assets/konnektor-uebersicht-dark.png" alt="Übersicht" width="100%"></td>
    <td><img src="docs/assets/konnektor-verbindung.png" alt="Verbindung" width="100%"></td>
  </tr>
  <tr>
    <td><img src="docs/assets/konnektor-karten.png" alt="Karten" width="100%"></td>
    <td><img src="docs/assets/konnektor-zertifikate.png" alt="Zertifikate" width="100%"></td>
  </tr>
</table>

<p align="center"><sub>Vorschau mit Demodaten · Hell-/Dunkelmodus folgen dem System</sub></p>

## Schnellstart

1. **Herunterladen:** [`TIMonitor-<Version>-Setup.exe`](https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest) — Windows 10 (ab 1809) oder 11, 64 Bit.
2. **Installieren:** ohne Administratorrechte nach `%LocalAppData%\Programs\TIMonitor`; die .NET-Laufzeit steckt schon im Installer.
3. **Verbinden:** Beim ersten Start öffnet sich das Fenster bei **Verbindung** — Adresse hin, Zertifikat rein, Kontext raus, speichern. Details siehe [Konnektor konfigurieren](#konfiguriert-den-konnektor).
4. **Optional Home Assistant:** Broker und Praxisname eintragen, fertig. Details siehe [Home Assistant](#home-assistant).

Ab jetzt meldet die App alles von selbst.

## Home Assistant

Voraussetzung ist ein MQTT-Broker (z. B. das Mosquitto-Add-on) mit eingebundener MQTT-Integration.
Aufgerufen wird das unter **Verbindung → Home Assistant**:

1. **An Home Assistant senden** einschalten — Transport **MQTT** ist voreingestellt.
2. Broker, Port (1883, mit TLS 8883), Benutzer, Passwort — **Verbindung testen**.
3. **Name der Praxis** vergeben. Er bildet das Kürzel der Entitäten; leer bleibt er beim Inhaber der SMC-B.
4. **Speichern & verbinden**.

Danach steht jede Praxis als eigenes Gerät da, Hersteller, Modell und Firmware aus dem Konnektor übernommen.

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
| `sensor.timonitor_<praxis>_clientsystem_ablauf` | Resttage Clientsystem-Zertifikat der App |
| `sensor.timonitor_<praxis>_clientsystem_<id>_ablauf` | Resttage weiterer hinterlegter Clientsystem-Zertifikate (`<id>` = Anfang des Fingerprints) |
| `sensor.timonitor_<praxis>_konnektor_ablauf` | Resttage des Konnektor-Zertifikats (gSMC-K) – Laufzeitende des Konnektors |
| `sensor.timonitor_<praxis>_letzter_abruf` | Zeitpunkt des letzten Abrufs |
| `sensor.timonitor_<praxis>_app_lebenszeichen` | letzte Meldung der App (Attribute `rechner`, `version`) |

`<iccsn>` steht für die letzten sechs Stellen der Kartennummer. Topics liegen unter
`timonitor/<praxis>/…`, die Discovery unter `homeassistant/…`.

- PC aus, App zu? Der Broker setzt per *Last Will* alle Sensoren der Praxis auf **nicht verfügbar**.
- Mehrere PCs derselben Praxis unter gleichem Namen halten die Praxis so lange für erreichbar, wie einer läuft.
- Karten, die während der Abwesenheit gezogen wurden, räumt die App beim nächsten Verbinden aus Home Assistant.

Automation für ablaufende Zertifikate, als Beispiel:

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

Wer keinen Broker will, nimmt stattdessen die **REST-API** von Home Assistant (Adresse plus langlebiges Zugriffstoken).

## Konfiguriert den Konnektor

Alles, was die App für den ersten Kontakt braucht, in Ruhe abgehakt:

1. **Adresse** — IP oder Hostname, optional mit Port (`192.168.1.10`, `10.0.0.5:8443`). TLS (https) bleibt üblicherweise an.
2. **Clientzertifikat** — `.p12`/`.pfx` des Clientsystems nebst Passwort. In der Konnektor-Administration muss dieses Clientsystem hinterlegt sein.
3. **Aufrufkontext** aus dem Infomodell — **Mandant-ID**, **Clientsystem-ID**, **Arbeitsplatz-ID**, dazu die **Benutzer-ID**, falls HBA-Zugriffe mit `4003 Keine User-ID angegeben` abbrechen.
4. **Freigaben im Infomodell** — der Arbeitsplatz muss EventService, CardService und CertificateService nutzen dürfen.
5. **Vertrauen prüfen** — beim ersten TLS-Handshake zeigt die App den Fingerprint. Mit dem aus der Konnektor-Administration abgleichen, erst dann freigeben.
6. **Ereignis-Abos** (optional) — die App lauscht ab TCP-Port **48150**. Die Windows-Firewall muss eingehende Verbindungen vom Konnektor dorthin lassen. Bleibt das Abo aus, fragt die App im Intervall ab, standardmäßig alle 5 Minuten.

Das Diagnose-Protokoll und **Bericht kopieren** erzeugen einen Text, in dem keine Passwörter stehen.

### Was die App ausliest

| Bereich | Quelle | Inhalt |
| --- | --- | --- |
| Konnektor | `connector.sds` | Hersteller, Produkt, Firmware/Hardware, Dienste und Versionen, TLS-Pflicht |
| Betriebszustand | `EventService.GetResourceInformation` | VPN TI und VPN SIS, aktive Fehlerzustände (`EC_*`) |
| Kartenterminals | `EventService.GetCardTerminals` | Name, CtId, IP, MAC, Slots, verbunden ja/nein |
| Karten | `EventService.GetCards` | SMC-B, HBA, eGK, gSMC-KT: Inhaber, ICCSN, Slot, Ablaufdatum |
| PIN-Status | `CardService.GetPinStatus` | verifiziert, Transport-PIN, gesperrt, Restversuche — reines Lesen |
| Zertifikate | `CertificateService.ReadCardCertificate` / `VerifyCertificate` | C.AUT, C.ENC, C.SIG, C.QES: Ablauf, Aussteller, Telematik-ID; OCSP auf Knopfdruck |
| Konnektor-Zertifikat | TLS-Handshake (gSMC-K) | Ablaufdatum = Laufzeitende des Konnektors (nur bei HTTPS) |
| Uhrzeit | HTTP-`Date`-Header | Abweichung der Konnektor-Uhr gegenüber dem PC |
| Live-Ereignisse | EventService-Abo + CETP | `CARD/INSERTED`, `CARD/REMOVED`, `CT/CONNECTED`, `CT/DISCONNECTED`, `CERT/CARD/STATUS` |

**Weitere Clientsystem-Zertifikate:** Der Konnektor gibt die Zertifikate anderer Clientsysteme über keine Schnittstelle heraus. Unter **Zertifikate → Zertifikat hinzufügen** lassen sich deshalb weitere Zertifikate als `.cer`/`.crt`/`.pem` (ohne Passwort) oder `.p12`/`.pfx` (Passwort nur zum einmaligen Lesen) hinterlegen, etwa von anderen Arbeitsplätzen oder dem Praxisverwaltungssystem. Gespeichert werden nur Name, Inhaber, Ablaufdatum und Fingerprint. Diese Zertifikate erscheinen in Liste, Ablaufkalender und Home Assistant und lösen dieselben Warnungen aus.

Versichertendaten aus der eGK (`ReadVSD`) werden nicht angefasst.

## Sicherheit

- Die Konnektor-Anbindung verlässt das **lokale Netz** nicht.
- Passwörter liegen DPAPI-verschlüsselt in `settings.json`, Zugriff nur durch den aktuellen Windows-Benutzer.
- Der private Schlüssel der P12 wandert nie auf die Platte, er bleibt im Speicher.
- Das Konnektor-Zertifikat wird nach deiner Bestätigung per SHA-256 gepinnt.
- Der CETP-Listener nimmt nur Verbindungen der Konnektor-Adresse an.
- Updates kommen ausschließlich per HTTPS von `git.jimmybones.de` und prüfen SHA-256 gegen `checksums.txt`.

Alles lokal unter `%AppData%\TIMonitor\`:

| Datei | Inhalt |
| --- | --- |
| `settings.json` | Sprache, Darstellung, Autostart, Updates, Konnektor- und HA-Zugang (Passwörter DPAPI-verschlüsselt) |
| `connector-history.json` | Konnektor-Verlauf, 14 Tage, abschaltbar |
| `connector-warnings.json` | bereits gemeldete Ablaufstufen und PIN-Zustände, verhindert doppelte Toasts |
| `error.log`, `update-install.log` | Fehler- und Update-Protokoll |

## Systemanforderungen

| | |
| --- | --- |
| Betriebssystem | Windows 10 ab 1809 oder Windows 11, 64 Bit (x64) |
| Laufzeit | im Installer enthalten (.NET 10 und Windows App SDK, self-contained) |
| Netz | LAN zum Konnektor, Zugang zum MQTT-Broker bzw. Home Assistant, HTTPS zu `git.jimmybones.de` für Updates |

## Entwicklung

Voraussetzungen: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), für den Installer [Inno Setup 6](https://jrsoftware.org/isinfo.php), für Releases PowerShell 7.

```powershell
# nur bauen -> publish\TIMonitor.exe
.\Build.ps1

# bauen, Installer und checksums.txt -> installer-out\
.\Build.ps1 -Version 1.1.0 -Installer

# Tests
dotnet test tests\TIMonitor.Tests.csproj

# Release auf Forgejo: Tag, Build, Release, Installer und Prüfsumme
$env:FORGEJO_TOKEN = "<Zugriffstoken mit write:repository>"
.\Release.ps1 -Version 1.1.0 -Notes "Neue Version"
```

Die App prüft `…/api/v1/repos/jimmybones/TI-Monitor/releases/latest`. Installierbar ist ein Release
erst, wenn `TIMonitor-<Version>-Setup.exe` und `checksums.txt` daran hängen. Vorabversionen wie
`1.1.0-beta.1` gehen nie automatisch an stabile Installationen.

## Lizenz

MIT — siehe [LICENSE](LICENSE).
