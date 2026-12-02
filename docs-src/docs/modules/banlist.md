# Banlist

Shows bans and mutes from your admin plugin in Discord, with slash commands to browse the banlist and a player's punishments. The banlist message can keep itself updated.

Three builds ship, one per admin plugin. Install the one that matches yours:

- **Banlist (CS2 SimpleAdmin)**
- **Banlist (Pisex)**
- **Banlist (IKS)**

All three share the same configuration and read the admin plugin's own database.

## Requirements

- Its own `Database Connection`, pointed at the database your admin plugin writes bans and mutes to.

## Settings

| Key | What it does |
| --- | --- |
| `Database Connection` | The admin plugin's database. |
| `Banlist Command` | Slash command to show the banlist. |
| `Punishments Command` | Slash command to show one player's punishments. |
| `Auto Update Banlist Message` | Keeps the banlist message refreshed. |
| `Menu Translations` | Display text for the menus. |
| `Status Emoji` / `Mute Type Emoji` | Emoji for ban status and mute type. |
| `Date Time Format` | How ban dates are shown. |
| `Response Embeds` | The reply embeds, shared [embed shape](../configuration.md#embed-shape). |

The menus let an admin select a ban, a mute or a player, and show whether a punishment is active, expired or lifted.
