# Server Status

Keeps one Discord message updated with the server's live status: map, player count and a connect link, refreshed on a timer.

<figure markdown="span">
  ![Live server status message with buttons](../images/server-status.png){ .screenshot }
  <figcaption>The status message: map image, player count and buttons.</figcaption>
</figure>

## Key settings

| Key | What it does |
| --- | --- |
| `Channel ID` | Channel holding the status message. |
| `Message ID` | The message that is edited in place. Leave empty on first run and the module posts one, then fill this in. |
| `Update Time` | How often the message is refreshed, in seconds. |
| `Server Status Embed` | The status embed, using the shared [embed shape](../configuration.md#embed-shape). |

The embed text runs through [placeholders](../placeholders.md), so `{Server.MapName}`, `{Server.OnlinePlayers}`, `{Server.MapImageUrl}` and the rest show live values.

## Buttons

Four optional buttons under the status message:

| Button | Notes |
| --- | --- |
| **Join** | A link button to a connect URL. |
| **Banlist** | Opens the banlist, per server name. |
| **Leaderboard** | Opens the leaderboard, per server name. |
| **Search Player** | Starts a player search. |

Each button has its own text, emoji and (for the non link ones) colour, and can be turned off.
