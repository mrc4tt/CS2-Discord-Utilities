# Placeholders

Text sent to Discord and the bot status support placeholders that the plugin replaces with live values before sending. They are written in curly braces.

## Player

Resolved from the player a feature is acting on (and `{Target.*}` for a second player, where a feature has one).

| Placeholder | Value |
| --- | --- |
| `{Player.Name}` | In game name |
| `{Player.SteamID}` | SteamID64 |
| `{Player.UserID}` | Server user id |
| `{Player.IP}` | Player IP, where exposed |
| `{Player.Country}` | Country from GeoIP |

Linked players also expose their Discord identity (id, mention, tag) where a feature uses it.

## Server

| Placeholder | Value |
| --- | --- |
| `{Server.Name}` | Hostname |
| `{Server.MapName}` | Current map |
| `{Server.MapImageUrl}` | Image of the current map, from the asset host |
| `{Server.JoinUrl}` | A one click connect link |
| `{Server.IP}` | Connect address |
| `{Server.Players}` | Current player count |
| `{Server.MaxPlayers}` | Slot count |

## Where to find the full list

The authoritative list for a given feature is in the comments of that feature's config, since modules add their own placeholders. Modules resolve placeholders through the core, so the same `{Player.*}` and `{Server.*}` values work everywhere.
