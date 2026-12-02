# Player Stats

A Discord slash command that looks up a player's stats. Members search by in game name, SteamID or linked Discord user, and the bot replies with the player's figures for the chosen server.

## Command

The command and its options are set under `Discord Command Data`:

| Setting | What it does |
| --- | --- |
| `Command Name` / `Command Description` | The slash command. |
| `Server Option Name` | Which server to read stats from, from `Servers List`. |
| `Search By Name Option` | Enables lookup by in game name. |
| `Search By SteamID Option` | Enables lookup by SteamID. |
| `Search By Discord User Option` | Enables lookup by linked Discord user. |

Each search type can be turned on or off and has its own option name and description.

## Search and results

- When a name matches several players, the bot shows a **Multiple Matches Found** select menu to pick from.
- A **Search Player Modal** lets a member type a query in a popup.
- The reply embeds cover the cases: stats found, multiple matches, not found, invalid format and player not linked.

All reply embeds use the shared [embed shape](../configuration.md#embed-shape) and run through [placeholders](../placeholders.md), so player stat tokens such as `{Player.Kills}`, `{Player.KD}` and `{Player.PlayedTime}` resolve in the output.
