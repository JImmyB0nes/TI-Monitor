# TI-Monitor-Karten

Zwei Karten für das Home-Assistant-Dashboard. Eine Installation bringt beide in den Dialog **Karte hinzufügen**.

<p align="center">
  <a href="https://my.home-assistant.io/redirect/hacs_repository/?owner=JImmyB0nes&repository=TI-Monitor&category=plugin"><img src="https://my.home-assistant.io/badges/hacs_repository.svg" alt="Home Assistant öffnen und das Repository im Home Assistant Community Store hinzufügen"></a>
</p>

<p align="center">
  <img src="../../docs/assets/karte-praxen-dunkel.png" alt="Karte TI-Monitor Praxen im Dunkelmodus: vier Praxen, die schlechteste zuerst, mit TI, SIS, SMC-B und dem nächsten Zertifikat" width="720"><br>
  <sub><b>TI-Monitor Praxen</b> · alle Praxen in einer Liste</sub>
</p>

<p align="center">
  <img src="../../docs/assets/karte-uebersicht-dunkel.png" alt="Karte TI-Monitor im Dunkelmodus: Praxis Dr. Muster mit Konnektor, VPN, Karten, Terminals, SMC-B-PIN, Zertifikaten und System" width="400"><br>
  <sub><b>TI-Monitor</b> · eine Praxis</sub>
</p>

<table>
  <tr>
    <td width="50%"><img src="../../docs/assets/karte-uebersicht-hell.png" alt="Dieselbe Praxiskarte im Hellmodus" width="100%"></td>
    <td width="50%"><img src="../../docs/assets/karte-praxen-hell.png" alt="Dieselbe Praxenliste im Hellmodus" width="100%"></td>
  </tr>
  <tr>
    <td><sub>Hellmodus, eine Praxis</sub></td>
    <td><sub>Hellmodus, mehrere Praxen</sub></td>
  </tr>
</table>

Die Bilder sind Vorschauen mit Demodaten (Praxis Dr. Muster). Beide Karten folgen dem Hell- und Dunkelmodus von Home Assistant. Die Texte richten sich nach der Sprache von Home Assistant, Deutsch oder Englisch.

Voraussetzung: TI-Monitor sendet die Praxen schon an Home Assistant, per MQTT oder REST. Siehe [Home Assistant](../../README.md#home-assistant) in der Projektanleitung.

## TI-Monitor

Die Karte einer Praxis. Sie zeigt Konnektor, VPN TI, VPN SIS, Betriebsfehler, Karten, Terminals, SMC-B, SMC-B-PIN, Zertifikatsabläufe und die Systemzeilen.

In den Karteneinstellungen wählst du die Praxis und setzt einen Haken je Entität. Ein Klick auf einen Wert öffnet die Details der Entität.

Kartenterminals stehen in einer eigenen Gruppe, ein Gerät pro Zeile. Rechts steht die Firmware, darunter Hersteller, Produkt und Adresse. Das gehört zu derselben Entität, die auch die Verbindung meldet – deshalb erscheint jedes Terminal nur einmal, obwohl es zwei Sensoren gibt. Ein Terminal, das nicht antwortet, fällt mit rotem Symbol auf; die Firmware bleibt dabei lesbar, weil die letzte bekannte Firmware nicht verschwindet. Bleibt die Firmware schuldig, steht dort **Unbekannt** – das Gerät taucht trotzdem auf, damit kein gezähltes Gerät spurlos fehlt.

Zertifikate sind nach Resttagen sortiert und nutzen dieselben Stufen wie die App: unter 90 Tagen, unter 30, unter 7 und abgelaufen.

Ohne eigene Auswahl zeigt die Karte alle Sensoren der Praxis, auch welche, die später dazukommen (eine neu gesteckte Karte). **Alle** stellt das wieder her. Sobald du einen einzelnen Haken änderst, gilt genau die gespeicherte Liste. **Keine** blendet alles aus.

## TI-Monitor Praxen

Eine eigene Karte für mehrere Praxen. Jede Zeile ist eine Praxis, die schlechteste zuerst: farbiger Punkt, Name, Status nur wenn er nicht in Ordnung ist, und die Bausteine TI, SIS, SMC-B und das nächste Zertifikat. Oben steht die Zahl der Praxen und entweder **Alles in Ordnung** oder die Zahl der Hinweise. Ein Klick auf die Zeile öffnet den Status-Sensor.

Ist die Praxis nicht verfügbar (App zu oder PC aus), zeigt die Zeile **Nicht verfügbar** und blendet die Bausteine aus. **Nicht erreichbar** bleibt sichtbar: der Konnektor antwortet nicht, die App meldet das aber noch.

In den Einstellungen gibt es zwei Hakenlisten:

- **Anzeigen** – Status, VPN TI, VPN SIS, SMC-B, SMC-B-PIN, Betriebsfehler, Nächstes Zertifikat. Voreingestellt sind Status, VPN TI, VPN SIS, SMC-B und das nächste Zertifikat.
- **Praxen** – ohne eigene Auswahl jede Praxis, auch welche, die später dazukommen. **Alle** stellt das wieder her. Ein einzelner Haken speichert genau diese Liste. **Keine** leert die Karte.

## Über HACS installieren

Das Repository ist [`JImmyB0nes/TI-Monitor`](https://github.com/JImmyB0nes/TI-Monitor). HACS und der Home-Assistant-Marketplace installieren daraus nur die Kartendatei, nicht die Windows-App. Der Button oben trägt das Repository ein (Kategorie **Dashboard**, im Backend `plugin`).

1. HACS oder Marketplace öffnen, den Button nutzen oder unter **Frontend** bzw. **Dashboard** das Repository `https://github.com/JImmyB0nes/TI-Monitor` hinzufügen.
2. Als Version **main** wählen. Die Versionen `v1.3.x` sind die Windows-App und enthalten die Karte nicht.
3. Herunterladen und die Seite neu laden (Strg+F5).
4. Dashboard bearbeiten → **Karte hinzufügen** → **TI-Monitor** oder **TI-Monitor Praxen**.

HACS liest `dist/ti-monitor-card.js` auf dem Branch `main`. Das ist dieselbe Datei wie `homeassistant/ti-monitor-card/ti-monitor-card.js`. Eine Datei registriert beide Karten.

## Manuell installieren

1. `ti-monitor-card.js` aus diesem Ordner nach `/config/www/ti-monitor-card.js` kopieren.
2. Im Benutzerprofil den **Erweiterten Modus** einschalten.
3. **Einstellungen → Dashboards → ⋮ → Ressourcen → Ressource hinzufügen**
   - URL: `/local/ti-monitor-card.js`
   - Typ: **JavaScript-Modul**
4. Home Assistant neu laden (Strg+F5).
5. Dashboard bearbeiten → **Karte hinzufügen**.

## YAML

`show` weglassen, dann sind alle Entitäten der Praxis sichtbar. Mit `show` nur die genannten.

```yaml
type: custom:ti-monitor-card
entity: sensor.timonitor_praxis_muster_status
show:
  - sensor.timonitor_praxis_muster_status
  - binary_sensor.timonitor_praxis_muster_erreichbar
  - binary_sensor.timonitor_praxis_muster_vpn_ti
  - binary_sensor.timonitor_praxis_muster_vpn_sis
  - sensor.timonitor_praxis_muster_betriebsfehler
  - sensor.timonitor_praxis_muster_smcb_083818_ablauf
```

`entity` darf der Status-Sensor oder eine andere Entität derselben Praxis sein.

Die Praxen-Karte braucht keine Entität. `practices` und `columns` weglassen, dann gelten alle Praxen und die voreingestellten Spalten.

```yaml
type: custom:ti-monitor-practices-card
columns:
  - status
  - vpn_ti
  - vpn_sis
  - smcb
  - cert
```

Spalten: `status`, `vpn_ti`, `vpn_sis`, `smcb`, `pin`, `faults`, `cert`. Eine Liste unter `practices` nennt die Status-Sensoren, die in der Karte bleiben.
