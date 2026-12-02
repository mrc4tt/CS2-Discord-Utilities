# RCON

Run server commands from Discord with a slash command. The command targets a server from your list and is gated by role.

## Settings

| Key | What it does |
| --- | --- |
| `Servers List` | The servers a command can be sent to. |
| `Server` | This server's entry in the list. |
| `Admin Roles ID` | Roles allowed to run the command. |
| `Discord Rcon Command` | The slash command name and description. |
| `Discord Server Option` | The option that picks the target server. |
| `Discord Command Option` | The option that holds the command to run. |

The reply uses **Command Sent** and **Command Failed** embeds, each with a silent response option so the reply shows only to the user who ran it.

!!! warning "Gate this tightly"
    RCON runs arbitrary server commands. Restrict `Admin Roles ID` to trusted roles only.
