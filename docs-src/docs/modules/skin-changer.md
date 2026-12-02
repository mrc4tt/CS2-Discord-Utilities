# Skin Changer

Lets players choose weapon skins, knives, gloves and agents through Discord slash commands. The choice applies on the server the player picks.

Two builds ship, pick the one that matches your setup:

- **Skin Changer (CounterStrikeSharp)** for a CounterStrikeSharp based skin system.
- **Skin Changer (Metamod)** for a Metamod based one.

Both share the same configuration and commands.

!!! tip "Video"
    See it in action: [Skin Changer demo on YouTube](https://www.youtube.com/watch?v=z4IX8gj4asA).

## Commands

Each category is its own slash command, and each can be turned on or off and gated by a role:

| Setting | What it does |
| --- | --- |
| `Weapon Skins Command` | The skins command. |
| `Knifes Command` | The knives command. |
| `Gloves Command` | The gloves command. |
| `Agents Command` | The agents command. |

Each command block has `Enabled`, a `Required Role`, the command name and description, and option names for the server, team and category the player is choosing.

## Settings

| Key | What it does |
| --- | --- |
| `API Base Url` | Where the skin, knife, glove and agent lists are fetched. Defaults to `https://cs2du.miksen.me`. Change it only if you host your own lists. |
| `Servers List` | The servers a player can apply a skin to. |
| `Menu Emotes` / `Rarity Emotes` | Emoji shown in the menus and per rarity. |
| `Menu Translations` / `Categories Names` / `Skin Wear Names` | Display text for the menus. |
| `Buttons Color` | Colour of the menu buttons. |
| `Response Embeds` | The reply embeds, shared [embed shape](../configuration.md#embed-shape). |

The lists come from the asset host, so the default works out of the box.
