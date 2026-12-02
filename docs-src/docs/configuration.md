# Configuration

The core config is generated on first load under:

```
csgo/addons/counterstrikesharp/configs/plugins/DiscordUtilities/DiscordUtilities.json
```

Each module that you install generates its own config next to it, in its own folder.

!!! note
    Restart the server after every config change.

## Core settings

| Setting | What it does |
| --- | --- |
| **Bot Token** | Your Discord bot token. Required. Keep it secret. |
| **Guild ID** | The Discord server the bot operates in. |
| **Database** | Host, port, name, user and password for MySQL or MariaDB. |
| **API Base Url** | Where the plugin fetches map images, the join page and the version manifest. Defaults to `https://cs2du.miksen.me`. Leave it unless you host your own. |

Discord IDs (guild, channel, role) are stored as strings in the config. If an ID is empty or invalid the feature that needs it is disabled and the console logs a clear error once, rather than crashing.

## API Base Url

The core plugin and the Skin Changer modules read their assets from `API Base Url`:

- `/MapImages/<map>.png` for the `{Server.MapImageUrl}` placeholder
- `/API/join.html` for the `{Server.JoinUrl}` placeholder
- `/module_versions.json` for the update check

The default host serves all of these. You only need to change it if you run your own mirror.

## Embeds

Many features send Discord embeds that are configured in the same shape: `Content`, `Title`, `Description`, `Fields`, `Thumbnail`, `Image`, `Color`, `Footer`. Fields are written as `title;description;inline`, joined with `|`. Colours are a hex value. Placeholders (see [Placeholders](placeholders.md)) are substituted before the embed is sent.
