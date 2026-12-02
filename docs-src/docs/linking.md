# Linking system

Linking ties a player's Steam account to their Discord account. Once linked, a player can receive a Discord role, be mentioned, and show their Discord identity through [placeholders](placeholders.md). The link is stored in the database and shared across every server on the same database.

The config lives under `Link System` in the core config.

## How a player links

1. In game, the player runs a link command (by default `!link` or `!discord`). The plugin gives them a short code.
2. In Discord, the player runs the `/link` slash command and enters that code.
3. The accounts are linked. The player gets the success embed, the link role if one is set, and, if configured, an announcement is posted to a channel.

Unlinking works with the in game unlink commands (by default `!unlink` or `!logout`).

<figure markdown="span">
  ![Link result embeds in Discord](images/linked.png){ .screenshot }
  <figcaption>The failed, success and already linked replies.</figcaption>
</figure>

## Link System settings

| Key | Default | What it does |
| --- | --- | --- |
| `Enabled` | `false` | Turns the linking system on. |
| `Response Server` | `false` | For multi server setups: exactly one server is the responder that handles the Discord `/link` interactions. Set this on one server only. |
| `Code Length` | `7` | Length of the generated link code. |

### Ingame Settings

| Key | Default | What it does |
| --- | --- | --- |
| `Link Commands` | `["link", "discord"]` | Chat commands that start linking. |
| `Unlink Commands` | `["unlink", "logout"]` | Chat commands that unlink. |
| `Link Permissions` | `@du/linked` | Admin flag granted to linked players (use it to gate other features). |
| `Send Message to Player After Linking` | `true` | Tells the player in chat once linked. |
| `Send Message to All After Linking` | `true` | Announces to all players in chat. |
| `Profile Linked Sound Effect` | `sounds/ui/xp_levelup.vsnd_c` | Sound played on a successful link. |

### Discord Settings

| Key | Default | What it does |
| --- | --- | --- |
| `Command Name` | `link` | The slash command name. |
| `Command Description` | ... | Slash command description. |
| `Command Option Name` | `code` | The option the player types the code into. |
| `Command Option Description` | ... | Option description. |
| `Send Embed to All After Linking (Channel ID)` | empty | Post a public embed to this channel on each link. Empty disables it. |
| `Link Role ID` | empty | Role granted to a linked member. Empty disables it. |

### Link Embeds

Four embeds, each using the shared [embed shape](configuration.md#embed-shape):

- **Success Embed** shown when the link works.
- **Failed Embed** shown when the code is wrong.
- **Already Linked Embed** shown when the account is already linked.
- **User Linked (All) Embed** the public announcement, when a channel is set.

The embeds support linking placeholders such as `{STEAM}` (the linked SteamID), `{CODE}`, and the `{DiscordUser.*}` tokens.

## Multi server note

On several servers sharing one database and one bot, set `Response Server` to `true` on a single server. That server answers the Discord `/link` interactions; the others still accept in game link commands, and the resulting link is visible everywhere through the shared database.
