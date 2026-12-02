# Chat Relay

Relays in game chat to Discord and, optionally, Discord messages back to the server. Player text going to Discord is filtered and mention safe.

<figure markdown="span">
  ![In game chat relayed to Discord](../images/chatlog.png){ .screenshot }
  <figcaption>All and team chat relayed to a Discord channel.</figcaption>
</figure>

<figure markdown="span">
  ![Discord message relayed into the game](../images/relay.png){ .screenshot }
  <figcaption>A Discord message appearing in game chat.</figcaption>
</figure>

The config has three sections.

## Chatlog

Relays normal chat to a Discord channel.

| Key | What it does |
| --- | --- |
| `Channel ID` | Channel the chat is relayed to. |
| `Blocked Words` | Words blocked from the relay. |
| `Display Commands` | Whether chat that starts a command is relayed. |
| `Muted Prefix` | Prefix shown for muted players. |
| `All Chat Embed` | Embed for all chat messages. |
| `Team Chat Embed` | Embed for team only messages. |

## Admin Chat

A separate channel for admin chat.

| Key | What it does |
| --- | --- |
| `Enabled` | Turns admin chat relay on. |
| `Admin Flag` | Flag whose chat counts as admin chat. |
| `Channel ID` | Channel for admin chat. |
| `Admin Chat Embed` | The embed used. |

## Discord Relay

Sends messages from a Discord channel into the game chat.

| Key | What it does |
| --- | --- |
| `Enabled` | Turns the Discord to game relay on. |
| `Channel ID` | Channel read for messages. |
| `Ingame Message Format` | How a Discord message appears in game. |

All embeds use the shared [embed shape](../configuration.md#embed-shape); text runs through [placeholders](../placeholders.md). Player text sent to Discord is sanitised against `@everyone`, `@here` and role or user mentions.
