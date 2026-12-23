# TI-Monitor cards

This folder holds the **source** of both dashboard cards. They are shipped and updated from the
[`JImmyB0nes/TI-Monitor-Card`](https://github.com/JImmyB0nes/TI-Monitor-Card) repository.

Why they are separate: Home Assistant treats a dashboard card as its own update entity and uses the latest
tag of the repository. If the card shared a repository with the Windows app, the update entity would pick up
the app release, which contains no `ti-monitor-card.js`.

| What | Where |
| --- | --- |
| Source, tests | `homeassistant/ti-monitor-card/` |
| Distribution, tags, guide | [`TI-Monitor-Card`](https://github.com/JImmyB0nes/TI-Monitor-Card) |
| Windows app, sensors | [`TI-Monitor`](https://github.com/JImmyB0nes/TI-Monitor) |

When the card is ready: open a pull request in `TI-Monitor`, merge it, then run
`./scripts/publish.sh 1.5.0` in the card repository. The script copies the file and the tests and sets the tag.

The cards are described in the [card guide](https://github.com/JImmyB0nes/TI-Monitor-Card).
