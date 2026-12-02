# Leaderboard

A Discord slash command that posts a leaderboard for a server, showing the top players by a stat.

## Command

Set under `Discord Command Data`:

| Key | What it does |
| --- | --- |
| `Allow Command` | Enables the slash command. |
| `Command Name` / `Command Description` | The slash command. |
| `Server Option` | Picks the server, from `Servers List`. |
| `Top List Option` | Picks which top list to show. |

The output embeds use the shared [embed shape](../configuration.md#embed-shape) and run through [placeholders](../placeholders.md).
