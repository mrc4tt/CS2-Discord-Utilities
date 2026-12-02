# Requirements

| Requirement | Notes |
| --- | --- |
| **.NET 10 Runtime** | Required by CounterStrikeSharp 1.0.369 and newer. |
| **CounterStrikeSharp 1.0.381** | The framework the plugin runs on. |
| **MySQL or MariaDB** | Stores the SteamID to Discord link and playtime. |
| **A Discord bot** | Your own bot application and token. See below. |

## Creating a Discord bot

1. Open the [Discord Developer Portal](https://discord.com/developers/applications) and create an application.
2. Add a bot to it and copy the bot token. You will paste this into the config.
3. Enable the privileged gateway intents the plugin needs (server members and message content).
4. Invite the bot to your server with the permissions your modules need (manage roles, send messages, create events).

Keep the bot token secret. Treat it like a password: never commit it, never paste it into a public channel.

## Database

Any reachable MySQL or MariaDB database works. The plugin creates its own tables on first run and never drops or renames columns, so it is safe to share one database across several servers.
