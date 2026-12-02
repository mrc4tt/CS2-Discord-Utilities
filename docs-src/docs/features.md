# Core features

These are built into the core plugin, no module required.

## Linking system

Ties a player's SteamID to their Discord account. A player runs a command in game to get a code, then sends it to the bot (or the reverse), and the two accounts are linked in the database. Linked players can then receive roles, be mentioned, and show up across features by their Discord identity.

## Custom bot status

Sets the bot's presence (playing, watching, listening) from a template you configure, with placeholders so it can show live values like the current map or player count.

## Timed roles

Grants or removes Discord roles based on how long a linked player has spent on the server, using the stored playtime.

## Admin commands

Server side `css_du_*` commands for linking, unlinking and managing data. Admin commands are permission gated.

## Custom variables and placeholders

Text that the plugin sends to Discord, and bot status, support placeholders such as `{Player.Name}` and `{Server.MapName}`. See [Placeholders](placeholders.md) for the full list.

## Cross server sync

Several servers that share one database and one bot stay in sync (linked players, link codes) through the bot, so a link made on one server is known on the others.
