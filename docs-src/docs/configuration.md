# Configuration

The core config is generated on first load under:

```
csgo/addons/counterstrikesharp/configs/plugins/DiscordUtilities/DiscordUtilities.json
```

Each installed module generates its own config in its own folder next to it.

!!! note
    Restart the server after every config change.

## Top level

| Key | Default | What it does |
| --- | --- | --- |
| `Bot Token` | empty | Your Discord bot token. Required. Keep it secret. |
| `Discord Server ID` | empty | The guild the bot operates in. |
| `Server IP` | `0.0.0.0:00000` | The connect address used in links and status. |
| `Use Custom Variables` | `true` | Enables the custom variable system below. |
| `Date Format` | `yyyy-MM-dd HH:mm:ss` | Format for `{Player.FirstJoin}` and `{Player.LastSeen}`. |
| `API Base Url` | `https://cs2du.miksen.me` | Where map images, the join page and the version manifest are fetched. |
| `Allow Timed Roles` | `false` | Enables the timed roles feature. |
| `Debug Messages` | `false` | Verbose console logging. |

## Database Connection

```json
"Database Connection": {
    "Host": "",
    "Port": 3306,
    "User": "",
    "Database": "",
    "Password": ""
}
```

Any reachable MySQL or MariaDB database. Tables are created on first run. The schema is safe to share across several servers on the same database.

## BOT Status

```json
"BOT Status": {
    "Update Status": true,
    "Status": 1,
    "Activity Type": 0,
    "Activity Text": "{Server.MapName} [Server.CustomOnlinePlayers]"
}
```

- **Update Status** turns the live presence on or off.
- **Status** is the Discord presence as a number: `0` online, `1` idle, `2` do not disturb, `4` invisible.
- **Activity Type** is the Discord activity as a number: `0` playing, `1` streaming, `2` listening, `3` watching, `5` competing.
- **Activity Text** supports [placeholders](placeholders.md) and custom variables.

<figure markdown="span">
  ![Bot presence showing map and player count](images/bot-status.png){ .screenshot }
  <figcaption>The bot presence, driven by Activity Text.</figcaption>
</figure>

## Link System

The linking config lives under `Link System`. See the [Linking system](linking.md) walkthrough for the full setup. The embeds (`Success`, `Failed`, `Already Linked`, `User Linked (All)`) use the shared embed shape below.

## Custom Variables

When `Use Custom Variables` is on, you define tokens under `Custom Variables`. Each token is a list of conditions that are checked in order; the first match wins, and a condition with no `Value` is the fallback.

```json
"Player.PlayedTimeNames": [
    { "Value": "{Player.PlayedTime}", "Operator": ">",  "ValueToCheck": "100", "ReplacementValue": "Active Player ({Player.PlayedTime}h)" },
    { "Value": "{Player.PlayedTime}", "Operator": ">=", "ValueToCheck": "50",  "ReplacementValue": "Beginner ({Player.PlayedTime}h)" },
    { "ReplacementValue": "Newbie ({Player.PlayedTime}h)" }
]
```

Operators: `==`, `!=`, `>`, `>=`, `<`, `<=`, and `~` (contains). A special `{Replace(find)(with)}` replacement rewrites text, for example stripping a `de_` map prefix. The variable name's prefix (`Player.`, `Target.`, `Server.`, `DiscordUser.`, `DiscordChannel.`) decides which data it resolves against.

## Embed shape

Features that send an embed share the same fields:

| Field | Notes |
| --- | --- |
| `Content` | Plain message text above the embed |
| `Title` | Embed title |
| `Description` | Embed body |
| `Fields` | `title;description;inline`, several joined with `|` |
| `Thumbnail` | Image URL (small, top right) |
| `Image` | Image URL (large) |
| `HEX Color` | For example `#99ff33` |
| `Footer` | Footer text |
| `Footer Timestamp` | Adds the current time to the footer |

All text fields run through [placeholders](placeholders.md) before sending.
