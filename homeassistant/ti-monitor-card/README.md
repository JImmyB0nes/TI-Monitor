# TI-Monitor-Karten

Der **Quelltext** beider Dashboard-Karten liegt hier. Ausgeliefert und aktualisiert
werden sie im Repo
[`JImmyB0nes/TI-Monitor-Card`](https://github.com/JImmyB0nes/TI-Monitor-Card).

Gründe für die Trennung: Home Assistant verwaltet eine Dashboard-Karte als eigene
Update-Entität und zieht dafür die neueste Marke des Repos. Teile sie sich das Repo mit
der Windows-App, greift die Update-Anzeige nach dem App-Release – und der enthält nun mal
keine `ti-monitor-card.js`.

| | Wo |
| --- | --- |
| Quelltext, Tests | `homeassistant/ti-monitor-card/` |
| Auslieferung, Marken, Anleitung | [`TI-Monitor-Card`](https://github.com/JImmyB0nes/TI-Monitor-Card) |
| Windows-App, Sensoren | [`TI-Monitor`](https://github.com/JImmyB0nes/TI-Monitor) |

Ablauf, wenn die Karte fertig ist: Im Repo `TI-Monitor` einen PR stellen, mergen, dann im
Karten-Repo `./scripts/publish.sh 1.5.0` – das übernimmt die Datei, die Tests und die Marke.

Die Funktionsbeschreibung der Karten steht in der
[Karte-Anleitung](https://github.com/JImmyB0nes/TI-Monitor-Card).
