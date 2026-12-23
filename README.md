<p align="center">
  <picture>
    <source media="(max-width: 600px) and (prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TI-Monitor/main/docs/brand/banner-narrow-dark.svg">
    <source media="(max-width: 600px)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TI-Monitor/main/docs/brand/banner-narrow-light.svg">
    <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TI-Monitor/main/docs/brand/banner-dark.svg">
    <img src="https://raw.githubusercontent.com/JImmyB0nes/TI-Monitor/main/docs/brand/banner-light.svg" alt="TI-Monitor. The control centre for the TI connector in your practice: VPN, cards and certificates at a glance." width="100%">
  </picture>
</p>

<p align="center">
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest"><img src="https://img.shields.io/github/v/release/JImmyB0nes/TI-Monitor?style=flat-square&labelColor=2b2e36&color=ff6a33&label=release" alt="Latest release"></a>
  <a href="https://github.com/JImmyB0nes/TI-Monitor/releases"><img src="https://img.shields.io/github/downloads/JImmyB0nes/TI-Monitor/total?style=flat-square&labelColor=2b2e36&color=ff6a33&label=downloads" alt="Release downloads"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-ff6a33?style=flat-square&labelColor=2b2e36" alt="Windows: 10 | 11 x64">
  <img src="https://img.shields.io/badge/.NET-10-ff6a33?style=flat-square&labelColor=2b2e36&logo=dotnet&logoColor=white" alt=".NET: 10">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-ff6a33?style=flat-square&labelColor=2b2e36" alt="license: MIT"></a>
  <a href="https://git.jimmybones.de/jimmybones/TI-Monitor"><img src="https://img.shields.io/badge/mirror-Forgejo-ff6a33?style=flat-square&labelColor=2b2e36&logo=forgejo&logoColor=white" alt="mirror: Forgejo"></a>
  <img src="https://komarev.com/ghpvc/?username=JImmyB0nes&repo=TI-Monitor&label=views&color=ff6a33&style=flat-square" alt="README views">
</p>

<p align="center">
  <a href="#what-it-looks-like">Preview</a> ·
  <a href="#features">Features</a> ·
  <a href="#quick-start">Quick start</a> ·
  <a href="#set-up-the-connector">Connector</a> ·
  <a href="#certificates">Certificates</a> ·
  <a href="#home-assistant">Home Assistant</a> ·
  <a href="#security">Security</a> ·
  <a href="#development">Development</a>
</p>

> [!IMPORTANT]
> The app **only reads from the connector**: it does not unlock cards, change PINs or sign anything.

## What it looks like

<p align="center">
  <img src="docs/assets/uebersicht-dunkel.png" alt="Connector window in dark mode: header with sections, state with key figures, history of the last 24 hours and notices" width="100%">
</p>

<table>
  <tr>
    <td width="50%"><img src="docs/assets/uebersicht-hell.png" alt="Overview in light mode" width="100%"></td>
    <td width="50%"><img src="docs/assets/zertifikate-dunkel.png" alt="Certificates as a list sorted by expiry" width="100%"></td>
  </tr>
  <tr>
    <td><b>Light and dark</b><br><sub>Switch with the moon/sun at the top right or under Settings → General.</sub></td>
    <td><b>Certificates</b><br><sub>Connector (gSMC-K), SMC-B, HBA, gSMC-KT and client systems, sorted by expiry with a warning colour.</sub></td>
  </tr>
  <tr>
    <td><img src="docs/assets/karten-hell.png" alt="Cards with detail view and PIN status" width="100%"></td>
    <td><img src="docs/assets/einstellungen-dunkel.png" alt="Settings with tabs" width="100%"></td>
  </tr>
  <tr>
    <td><b>Cards</b><br><sub>Inserted cards with PIN status, properties and certificates, read-only.</sub></td>
    <td><b>Settings</b><br><sub>Tabs for general, notifications, connector and updates.</sub></td>
  </tr>
</table>

<p align="center">
  <img src="docs/assets/tray-menue.png" alt="Tray menu with icons" width="300"><br>
  <sub>Tray menu · all pictures are previews with demo data and show the German interface; the app is also available in English</sub>
</p>

## Features

The connector (Konnektor) links a German medical practice to the Telematikinfrastruktur (TI), the national health network. TI-Monitor keeps an eye on it.

| Feature | What it does |
| --- | --- |
| **Tray traffic light** | Green: all fine. Amber: notice. Red: fault or unreachable. Grey: not set up, or query running |
| **Control centre window** | Sections as tabs, state with key figures (reachable, VPN TI/SIS, live events, cards, terminals), 24-hour history and notices at a glance |
| **Full connector view** | SDS, operating errors, card terminals, cards, PIN status, certificates, clock drift |
| **Live events** | With a CETP subscription, "card inserted/removed" and "terminal connected/disconnected" arrive at once instead of with the next poll |
| **Windows toasts** | Connector unreachable, VPN offline, SMC-B not unlocked, PIN blocked, certificate expiry at 90/30/7 days; notices in the window can be dismissed with ✕ |
| **Home Assistant** | MQTT discovery with one device per practice, fixed sensors and a *Last Will* ("unavailable" when the PC is off) |
| **Dashboard cards** | **TI-Monitor** for one practice and **TI-Monitor Practices** as a list, installable through [HACS](#home-assistant) |
| **Certificates** | Including the connector lifetime (gSMC-K) and further client system certificates that you add yourself |
| **14-day history** | Reachability, VPN, SMC-B and HBA as day tiles with an hourly view |
| **Expiry calendar** | All certificate dates as `.ics` for Outlook, with reminders |
| **Updates** | Releases from git.jimmybones.de, verified with SHA-256, optionally installed silently |
| **Autostart** | Starts silently in the tray at logon; monitoring waits for a configurable time (default 45 s) and for the network if needed, which avoids false alarms |
| **Appearance and language** | Light and dark, German and English |

**Usage:** a left click on the tray icon opens the control centre. The right-click menu offers *Query now*, updates, settings, autostart, notifications and exit. Closing the window does not stop monitoring; it continues in the background.

## Quick start

1. **Download:** [`TIMonitor-<Version>-Setup.exe`](https://git.jimmybones.de/jimmybones/TI-Monitor/releases/latest) for Windows 10 (from 1809) or 11, 64-bit.
2. **Install:** no administrator rights needed, installs to `%LocalAppData%\Programs\TIMonitor`. The .NET runtime is included in the installer.
3. **Connect:** the **Connection** section opens on first start. Enter address, client certificate and call context, then choose **Save & connect**. See [Set up the connector](#set-up-the-connector).
4. **Home Assistant (optional):** enter broker and practice name. See [Home Assistant](#home-assistant).

From then on the app reports by itself.

## Set up the connector

1. **Address:** IP or host name, optionally with a port (`192.168.1.10`, `10.0.0.5:8443`). TLS (https) normally stays on.
2. **Client certificate:** `.p12`/`.pfx` of the client system with its password. The client system must be registered in the connector administration.
3. **Call context** from the information model: **client ID (Mandant)**, **client system ID**, **workplace ID**. The **user ID** is needed only if HBA access fails with `4003 Keine User-ID angegeben`.
4. **Permissions in the information model:** the workplace must be allowed to use EventService, CardService and CertificateService.
5. **Check the fingerprint:** on the first TLS handshake the app shows the SHA-256 fingerprint. Compare it with the connector administration and only then trust it. If the certificate changes later, the app warns you explicitly.
6. **Event subscriptions** (optional): the app listens from TCP port **48150**. The Windows firewall must allow incoming connections from the connector. Without a subscription the app polls at an interval, every 5 minutes by default.

The diagnostic log and the **Report** contain no passwords.

### What the app reads

| Area | Source | Content |
| --- | --- | --- |
| Connector | `connector.sds` | Vendor, product, firmware/hardware, services and versions, TLS requirement |
| Operating state | `EventService.GetResourceInformation` | VPN TI and VPN SIS, active error states (`EC_*`) |
| Card terminals | `EventService.GetCardTerminals` | Name, CtId, IP, MAC, slots, connected yes/no |
| Cards | `EventService.GetCards` | SMC-B, HBA, eGK, gSMC-KT: holder, ICCSN, slot, expiry date |
| PIN status | `CardService.GetPinStatus` | verified, transport PIN, blocked, attempts left (read-only) |
| Certificates | `CertificateService.ReadCardCertificate` / `VerifyCertificate` | C.AUT, C.ENC, C.SIG, C.QES: expiry, issuer, telematics ID; OCSP on request |
| Connector certificate | TLS handshake (gSMC-K) | Expiry date = end of life of the connector (HTTPS only) |
| Clock | HTTP `Date` header | Drift of the connector clock against the PC |
| Live events | EventService subscription + CETP | `CARD/INSERTED`, `CARD/REMOVED`, `CT/CONNECTED`, `CT/DISCONNECTED`, `CERT/CARD/STATUS` |

Insured persons' data on the eGK (`ReadVSD`) is not read.

## Certificates

The **Certificates** section lists all expiry dates, the most urgent first:

- **Connector (gSMC-K):** the TLS certificate of the connector. Its expiry is the end of life of the connector, so order a lifetime extension or a replacement in time.
- **SMC-B, HBA, gSMC-KT:** from the inserted cards.
- **Client system of the app:** the P12 that TI-Monitor uses to sign in.
- **Further client systems:** through **Add certificate**, as `.cer`/`.crt`/`.pem` (no password) or `.p12`/`.pfx` (password used once for reading), for example from other workplaces or the practice management system. The connector does not expose these through any interface. Only name, holder, expiry and fingerprint are stored; remove an entry with the ✕ in its row.

The same applies to all of them: a warning with a toast at 90, 30 and 7 days and on expiry, an entry in the expiry calendar and a sensor in Home Assistant.

## Home Assistant

This app provides the sensors. The matching dashboard cards live in the
[TI-Monitor-Card](https://github.com/JImmyB0nes/TI-Monitor-Card) repository and are updated there.

<p align="center">
  <a href="https://my.home-assistant.io/redirect/hacs_repository/?owner=JImmyB0nes&repository=TI-Monitor-Card&category=plugin"><img src="https://my.home-assistant.io/badges/hacs_repository.svg" alt="Add the dashboard cards to Home Assistant"></a>
</p>

<p align="center">
  <img src="docs/assets/karte-praxen-dunkel.png" alt="TI-Monitor Practices card in dark mode: four practices, the worst first, with TI, SIS, SMC-B and the next certificate" width="720"><br>
  <sub><b>TI-Monitor Practices</b> · all practices in one list, the worst first</sub>
</p>

<p align="center">
  <img src="docs/assets/karte-uebersicht-dunkel.png" alt="TI-Monitor card in dark mode for one practice: connector, VPN, cards, terminals, SMC-B PIN, certificates and system" width="400"><br>
  <sub><b>TI-Monitor</b> · one practice. Tick each entity you want in the settings.</sub>
</p>

Setup, light mode and the settings of both cards are described in the
[card guide](https://github.com/JImmyB0nes/TI-Monitor-Card).

<p align="center">
  <img src="docs/assets/home-assistant-dashboard.png" alt="Home Assistant dashboard with the TI-Monitor sensors: connector, VPN TI/SIS, operating errors, cards, terminals, SMC-B PIN, certificate expiry and card status" width="360"><br>
  <sub>The same values as individual sensors (names changed)</sub>
</p>

You need an MQTT broker (for example the Mosquitto add-on) and the MQTT integration.
Set it up under **Connection → Home Assistant**:

1. Switch on **Send to Home Assistant**. The **MQTT** transport is preselected.
2. Enter broker, port (1883, or 8883 with TLS), user and password, then **Test connection**.
3. Set the **Practice name**. It forms the entity prefix; if empty, the holder of the SMC-B is used.
4. Set **Send every … minutes** (applies to MQTT and REST). `0` sends with every connector poll. A separate interval sends independently, even between two polls, with the last known state. With **Send changes immediately**, changes of state (VPN, card, status …) still go out at once.
5. **Save & connect**.

Every practice appears as its own device; vendor, model and firmware come from the connector.
The footer of the control centre shows the current state (for example "MQTT: 31 sensors · 14:02").

| Entity | Content |
| --- | --- |
| `binary_sensor.timonitor_<praxis>_erreichbar` | Connector reachable (`connectivity`) |
| `binary_sensor.timonitor_<praxis>_vpn_ti` / `_vpn_sis` | VPN TI / VPN SIS online |
| `binary_sensor.timonitor_<praxis>_live_ereignisse` | Event subscription active |
| `binary_sensor.timonitor_<praxis>_smcb_gesteckt` | SMC-B inserted |
| `sensor.timonitor_<praxis>_status` | `ok`, `warnung` (warning), `stoerung` (fault), `nicht_erreichbar` (unreachable), `abfrage_abgelehnt` (query rejected) |
| `sensor.timonitor_<praxis>_karten` / `_terminals` / `_betriebsfehler` | inserted cards, connected terminals, active errors |
| `sensor.timonitor_<praxis>_smcb_pin` | PIN state of the SMC-B (attributes `verifiziert`, `versuche_uebrig`) |
| `sensor.timonitor_<praxis>_smcb_<iccsn>_ablauf` | Days left, SMC-B (attributes `gueltig_bis`, `inhaber`, `terminal`, `iccsn`) |
| `sensor.timonitor_<praxis>_hba_<iccsn>_ablauf` | Days left, HBA |
| `sensor.timonitor_<praxis>_smckt_<iccsn>_ablauf` | Days left, gSMC-KT of the card terminal |
| `sensor.timonitor_<praxis>_konnektor_ablauf` | Days left, connector certificate (gSMC-K) |
| `sensor.timonitor_<praxis>_clientsystem_ablauf` | Days left, client system certificate of the app |
| `sensor.timonitor_<praxis>_clientsystem_<id>_ablauf` | Days left, further client system certificates (`<id>` = start of the fingerprint) |
| `sensor.timonitor_<praxis>_firmware` | Connector firmware (attributes `hersteller`, `produkt`, `produktcode`, `produkttyp`, `produkttyp_version`, `hardware`) |
| `sensor.timonitor_<praxis>_letzter_abruf` | Time of the last poll |
| `sensor.timonitor_<praxis>_app_lebenszeichen` | Last message from the app (attributes `rechner`, `version`) |

`<praxis>` is the practice name and `<iccsn>` the last six digits of the card number. The entity names are German in every language.
Topics are under `timonitor/<praxis>/…`, discovery is under `homeassistant/…`.

- PC off or app closed: the *Last Will* sets all sensors of the practice to **unavailable**.
- Several PCs of one practice under the same name keep the practice available as long as one is running.
- Cards that were removed while the app was not running are cleaned up in Home Assistant on the next connection.

Example automation for expiring certificates:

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
      message: "{{ state_attr(trigger.entity_id, 'friendly_name') }}: {{ trigger.to_state.state }} days left"
```

Without a broker, the Home Assistant **REST API** works too (address and long-lived access token).

## Security

- The connector link stays on the **local network**.
- Passwords are stored in `settings.json`, encrypted with DPAPI; only the signed-in Windows user can read them.
- The private key of the P12 stays in memory and is not stored anywhere.
- The connector certificate is pinned by SHA-256 after you confirm it; a changed certificate triggers a clear warning.
- The event listener accepts connections from the connector address only and rejects plain text if the connector requires TLS.
- Updates come only over HTTPS from `git.jimmybones.de` and are checked against `checksums.txt` (SHA-256).

Stored locally under `%AppData%\TIMonitor\`:

| File | Content |
| --- | --- |
| `settings.json` | Language, appearance, autostart, updates, connector and Home Assistant access, further certificates (metadata only) |
| `connector-history.json` | Connector history over 14 days (can be switched off) |
| `connector-warnings.json` | Expiry levels and PIN states already reported, prevents duplicate toasts |
| `error.log`, `update-install.log` | Error and update log |

If one of these files is briefly locked (for example by a virus scanner), the app does not overwrite it
with defaults; a damaged file is set aside as a copy first.

## System requirements

| | |
| --- | --- |
| Operating system | Windows 10 from 1809 or Windows 11, 64-bit (x64) |
| Runtime | included in the installer (.NET 10 and Windows App SDK, self-contained) |
| Network | LAN to the connector, access to the MQTT broker or Home Assistant, HTTPS to `git.jimmybones.de` for updates |

## Development

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0),
[Inno Setup 6](https://jrsoftware.org/isinfo.php) for the installer, PowerShell 7 for releases.

```powershell
# build only -> publish\TIMonitor.exe
.\Build.ps1

# build, installer and checksums.txt -> installer-out\
.\Build.ps1 -Version 1.3.2 -Installer

# tests
dotnet test tests\TIMonitor.Tests.csproj

# release on Forgejo: tag, build, release, installer and checksum
$env:FORGEJO_TOKEN = "<access token with write:repository>"
.\Release.ps1 -Version 1.3.2 -Notes "New version"
```

`Build.ps1` always runs the test suite before it builds anything; `-SkipTests` skips it for a quick
trial run. `Release.ps1` calls the build without that switch, so it only publishes when all tests pass.

The app queries `…/api/v1/repos/jimmybones/TI-Monitor/releases/latest`. A release can be installed only
once `TIMonitor-<Version>-Setup.exe` and `checksums.txt` are attached.
Pre-releases such as `1.2.0-beta.1` never go to stable installations automatically.

**Rendering the previews again:** `docs/tools/render-screenshots.py` rebuilds the control centre window as
HTML with demo data (colours from `ThemeService.cs`, icons from `AppIcon.cs`) and renders it with Chromium:

```powershell
pip install playwright
python -m playwright install chromium
python docs/tools/render-screenshots.py docs/assets
```

## License

Released under the [MIT License](LICENSE).

---

<p align="center">
  <sub><a href="https://jimmybones.de">jimmybones.de</a> · <a href="https://github.com/JImmyB0nes">More projects by JImmyB0nes</a></sub>
</p>
