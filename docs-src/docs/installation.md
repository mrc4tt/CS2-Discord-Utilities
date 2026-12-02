# Installation

## 1. Download

Grab the latest release from GitHub:

[Latest release :material-download:](https://github.com/mrc4tt/CS2-Discord-Utilities/releases/latest){ .md-button .md-button--primary }

Two archives are published. They are either/or, pick one:

| Archive | Contents |
| --- | --- |
| `DiscordUtilities.zip` | Core plugin and the shared API only. |
| `DiscordUtilitiesWithModules.zip` | Core plugin plus every module. Remove the modules you do not want from `plugins/` afterwards. |

## 2. Extract

Unzip the archive into your server's CounterStrikeSharp directory:

```
csgo/addons/counterstrikesharp/
```

The archive already has the correct `plugins/` and `shared/` layout, so it merges straight in.

!!! warning "Keep the shared API where it is"
    `DiscordUtilitiesAPI.dll` ships once under `shared/`. Do not copy it into a plugin folder: that creates a second copy of the type and the capability resolves to nothing, so modules stop seeing the core plugin.

## 3. Restart

Restart the server once so CounterStrikeSharp loads the new plugins.

## 4. Configure

Open the generated config and fill in your bot token and database details, then restart again. See [Configuration](configuration.md).

!!! note
    After any configuration change you must restart the server for it to take effect.

## 5. Verify

In the server console you should see the plugin report its loaded version and, if any modules are installed, a line listing them. If a module is outdated the console says so and links to the latest release.
