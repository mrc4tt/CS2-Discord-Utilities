# Giveaways

Run giveaways from Discord. Players enter with a button on the giveaway message, and the module tracks entries in its own database.

## Requirements

- Its own database, configured under the module's `Database Connection`.

## Settings

| Key | What it does |
| --- | --- |
| `Giveaways List` | The giveaways you define. |
| `Check Giveaways Server` | The server that runs the giveaway checks. |
| `Discord Button` | The enter button text, colour and emoji. |
| `Log Joined Players` | Logs who entered. |
| `Database Connection` | The giveaways database (MySQL). |

Each entry in `Giveaways List` (for example `giveaway1`) describes one giveaway. The enter button lets members join from the giveaway message.
