# Placeholders

Text that the plugin sends to Discord, and the bot status, support placeholders that are replaced with live values before sending. Modules resolve them through the core, so the same tokens work everywhere.

## Player

Resolved from the player a feature acts on. The same tokens exist with a `Target.` prefix for a second player, where a feature has one (for example `{Target.Name}`).

| Placeholder | Value |
| --- | --- |
| `{Player.Name}` | In game name |
| `{Player.NameWithoutEmoji}` | Name without emoji |
| `{Player.UserID}` | Server user id |
| `{Player.SteamID32}` | SteamID32 |
| `{Player.SteamID64}` | SteamID64 |
| `{Player.IpAddress}` | Player IP address |
| `{Player.CommunityUrl}` | Steam community profile URL |
| `{Player.PlayedTime}` | Played time, in minutes |
| `{Player.FirstJoin}` | First join, formatted with Date Format |
| `{Player.LastSeen}` | Last seen, formatted with Date Format |
| `{Player.TeamShortName}` | Team short name (for example CT) |
| `{Player.TeamLongName}` | Team long name |
| `{Player.TeamNumber}` | Team number |
| `{Player.Kills}` | Kills this match |
| `{Player.Deaths}` | Deaths this match |
| `{Player.KD}` | Kill/death ratio |
| `{Player.Assists}` | Assists this match |
| `{Player.Points}` | Score |
| `{Player.CountryShort}` | Country code, from GeoIP |
| `{Player.CountryLong}` | Country name, from GeoIP |
| `{Player.CountryEmoji}` | Country flag emoji |
| `{Player.DiscordGlobalname}` | Discord global name (linked players) |
| `{Player.DiscordDisplayName}` | Discord display name (linked players) |
| `{Player.DiscordAvatar}` | Discord avatar URL (linked players) |
| `{Player.DiscordPing}` | Discord mention (linked players) |
| `{Player.DiscordID}` | Discord user id (linked players) |

## Server

| Placeholder | Value |
| --- | --- |
| `{Server.Name}` | Hostname |
| `{Server.MapName}` | Current map |
| `{Server.MapImageUrl}` | Image of the current map, from the asset host |
| `{Server.JoinUrl}` | One click connect link |
| `{Server.IP}` | Connect address |
| `{Server.OnlinePlayers}` | Players online |
| `{Server.OnlinePlayersAndBots}` | Players and bots online |
| `{Server.OnlineBots}` | Bots online |
| `{Server.MaxPlayers}` | Slot count |
| `{Server.Timeleft}` | Time left on the map |
| `{Server.TeamScoreCT}` | CT score |
| `{Server.TeamScoreT}` | T score |

## Discord user

| Placeholder | Value |
| --- | --- |
| `{DiscordUser.DisplayName}` | Display name |
| `{DiscordUser.GlobalName}` | Global name |
| `{DiscordUser.ID}` | User id |

## Discord channel

| Placeholder | Value |
| --- | --- |
| `{DiscordChannel.Name}` | Channel name |
| `{DiscordChannel.ID}` | Channel id |
| `{DiscordChannel.Message}` | Message text |

## Custom variables

Turn on **Use Custom Variables** in the core config and define your own tokens under **Custom Variables**. Each custom variable is tied to a type (player, target, server, Discord user or Discord channel) and is resolved alongside the built in ones.
