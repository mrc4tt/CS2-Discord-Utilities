# Troubleshooting

## The bot does not come online

- Check the bot token in the config. A wrong or revoked token stops the bot from connecting.
- Make sure the privileged gateway intents (server members, message content) are enabled for the bot in the Discord Developer Portal.
- Read the server console on startup: the plugin logs a clear error when the token or an ID is missing or invalid.

## A module says the capability is missing, or does nothing

- Confirm `DiscordUtilitiesAPI.dll` is under `shared/` and is not also copied into any plugin folder. A duplicate copy makes the capability resolve to nothing.
- Confirm the core plugin loaded before the module. The console lists the loaded modules on startup.

## Linking or data does not sync between servers

- Cross server sync needs the servers to share one database and one bot.
- Check that each server reaches the database and that the bot is the same application on all of them.

## A feature that posts to Discord is silent

- An empty or invalid channel or role ID disables that feature. The console logs which ID is missing once at startup.
- Check the bot has permission in the target channel (send messages, embed links, and for events, manage events).

## Map image or join link is blank

- These come from `API Base Url`. If you changed it, make sure your host serves `/MapImages/<map>.png` and `/API/join.html`.
- A map with no image simply has no thumbnail. You can contribute one; see the asset host.

## The console says a module is outdated

- The plugin checks module versions against a published manifest. Download the latest release and replace the module.
