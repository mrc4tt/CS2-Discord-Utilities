# Developer API

Discord Utilities exposes a stable public API so your own CounterStrikeSharp plugin can talk to Discord through the same bot, without touching Discord.Net or the database directly.

The contract ships as `DiscordUtilitiesAPI.dll` under `shared/`. It is a binary contract: members are added, never renamed or removed.

## Getting the capability

Reference the shared DLL with `<Private>false</Private>`, then resolve the capability on `OnAllPluginsLoaded`:

```csharp
private IDiscordUtilitiesAPI? DiscordUtilities;

public override void OnAllPluginsLoaded(bool hotReload)
{
    DiscordUtilities = new PluginCapability<IDiscordUtilitiesAPI>("discord_utilities").Get();
    DiscordUtilities!.DiscordUtilitiesEventHandlers += OnDiscordEvent;
    DiscordUtilities.CheckVersion(ModuleName, ModuleVersion);
}

public override void Unload(bool hotReload)
{
    if (DiscordUtilities != null)
        DiscordUtilities.DiscordUtilitiesEventHandlers -= OnDiscordEvent;
}
```

!!! warning "Reference the shared DLL, do not copy it"
    Keep `<Private>false</Private>`. A second copy of the DLL in your plugin folder makes the capability resolve to null.

The capability name `discord_utilities` is fixed.

## Interface

### Messaging

| Member | Purpose |
| --- | --- |
| `SendMessageToChannel(channelId, content, embed, components)` | Post a message to a channel. |
| `SendCustomMessageToChannel(customId, channelId, content, embed, components, saveMessage)` | Post a message tagged with your own id, optionally stored for later. |
| `SendRespondToMessage(messageId, channelId, content, embed, components)` | Reply to a message. |
| `UpdateMessage(messageId, channelId, content, embed, components)` | Edit a message in place. |
| `SendDirectMessage(userId, content, embed, components)` | DM a user. Returns whether it sent. |
| `RemoveSavedCustomMessage(messageId)` | Drop a stored custom message. |
| `IsCustomMessageSaved(messageId)` | Whether a custom message is stored. |
| `GetMessageDataFromCustomMessage(messageId)` | The stored `MessageData`, or null. |

### Interactions

| Member | Purpose |
| --- | --- |
| `RegisterNewSlashCommand(Commands.Builder)` | Register a slash command. Call after `BotLoaded`. |
| `SendRespondMessageToInteraction(interactionId, content, embed, components, deleteOriginalInteraction, silent)` | Respond to a component interaction. |
| `SendRespondModalToInteraction(interactionId, Modal.Builder)` | Open a modal in response to an interaction. |
| `SendRespondMessageToSlashCommand(interactionId, content, embed, components, silent)` | Respond to a slash command. |
| `SendRespondModalToSlashCommand(interactionId, Modal.Builder)` | Open a modal in response to a slash command. |

### Players and linking

| Member | Purpose |
| --- | --- |
| `IsPlayerLinked(player)` | Whether the player has a linked Discord account. |
| `IsPlayerDataLoaded(player)` | Whether DU player data is loaded. Check before reading it. |
| `GetUserDataByPlayerController(player)` | The linked `UserData`, or null. |
| `GetUserDataByUserID(userId)` | `UserData` by Discord id, or null. |
| `GetLinkedPlayers()` | Map of SteamID64 to Discord id. |

### Roles

| Member | Purpose |
| --- | --- |
| `AddRolesToUser(userId, rolesIds)` | Add roles to a member. |
| `RemoveRolesFromUser(userId, rolesIds)` | Remove roles from a member. |
| `RemoveAllUsersFromRole(roleId)` | Strip a role from everyone. |

### Utility

| Member | Purpose |
| --- | --- |
| `DiscordUtilitiesEventHandlers` | The event you subscribe to. |
| `TriggerEvent(event)` | Raise an event. Raise on the game thread. |
| `GetEmbedBuilderFromConfig<T>(obj, replacedVariables)` | Build an embed from a config section that has the embed shape. |
| `ReplaceVariables(text, builder)` | Resolve placeholders in text. |
| `CheckVersion(moduleName, moduleVersion)` | Register your module for the version check. |
| `SendConsoleMessage(text, MessageType)` | Log to console with DU colours. |
| `Debug()` | Whether debug logging is on. |
| `IsBotLoaded()` | Whether the bot is connected. |
| `IsDatabaseLoaded()` | Whether the database is ready. |

## Events

Subscribe to `DiscordUtilitiesEventHandlers` and switch on the record type. All events are raised on the game thread.

| Event | Raised when |
| --- | --- |
| `BotLoaded()` | The bot is connected. Do bot dependent setup here. |
| `ServerDataLoaded()` | Server data is ready. |
| `PlayerDataLoaded(player)` | A player's DU data is loaded. |
| `LinkedUserDataLoaded(User, player)` | A linked player's Discord data is loaded. |
| `LinkedUserRolesUpdated(User, addedRoles, removedRoles)` | A linked member's roles changed. |
| `MessageReceived(Message, User)` | A message was received. |
| `CustomMessageReceived(CustomID, Message, User, isStored)` | A message tagged with your custom id was received. |
| `SlashCommandExecuted(Command, User)` | A slash command was run. |
| `InteractionCreated(Interaction, User)` | A button or select interaction happened. |
| `ModalSubmited(ModalData, User)` | A modal was submitted. |
| `ExecuteCustomCommands(server, Commands)` | A request to run server commands. |

```csharp
private void OnDiscordEvent(object? sender, IDiscordUtilitiesEvent ev)
{
    switch (ev)
    {
        case BotLoaded:
            // register slash commands, start status timers
            break;
        case SlashCommandExecuted e:
            // e.Command.CommandName, e.Command.InteractionId, e.User
            break;
        case InteractionCreated e:
            // e.Interaction.CustomId, e.Interaction.SelectedValues
            break;
    }
}
```

## Builders

| Builder | Use |
| --- | --- |
| `Commands.Builder` | Define a slash command: `commandData` (name, description), `commandOptions` (each with a `SlashCommandOptionsType` and optional `Choices`). |
| `Embeds.Builder` | Build an embed. Carries `fields` (`FieldsData`) plus the embed shape. Often built from config with `GetEmbedBuilderFromConfig`. |
| `Components.Builder` | Buttons and select menus. Buttons take a `ButtonColor`. |
| `Modal.Builder` | A modal with text inputs, each a `TextInputStyle`. |
| `ReplaceVariables.Builder` | The data placeholders resolve against: `ServerData`, `PlayerData`, `TargetData`, `DiscordChannel`, `DiscordUser`, `CustomVariables`. |

Example, replacing placeholders for a player:

```csharp
var text = DiscordUtilities!.ReplaceVariables("{Player.Name} ({Player.Kills}/{Player.Deaths})",
    new ReplaceVariables.Builder { PlayerData = player });
```

## Enums

```csharp
enum MessageType { Failed = 6, Success = 10, Debug = 11, Error = 12, Other = 13 }

enum SlashCommandOptionsType {
    SubCommand = 1, SubCommandGroup = 2, String = 3, Integer = 4,
    Boolean = 5, User = 6, Channel = 7, Role = 8, Mentionable = 9, Number = 10
}

enum ButtonColor { Blurple = 1, Grey = 2, Green = 3, Red = 4 }

enum TextInputStyle { Short = 1, Paragraph = 2 }
```

## Data types

| Type | Fields |
| --- | --- |
| `UserData` | `GlobalName`, `DisplayName`, `ID`, `RolesIds` |
| `CommandData` | `CommandName`, `InteractionId`, `OptionsData`, `GuildId` |
| `CommandOptionsData` | `Name`, `Value`, `Type` |
| `MessageData` | `ChannelName`, `ChannelID`, `MessageID`, `Text`, `GuildId`, `Builders` |
| `InteractionData` | `ChannelName`, `ChannelID`, `MessageId`, `CustomId`, `InteractionId`, `SelectedValues`, `Builders`, `GuildId` |
| `ModalData` | `ChannelName`, `ChannelID`, `MessageId`, `CustomId`, `InteractionId`, `InputValues`, `GuildId` |

## Threading

The bot and database run on background threads. Marshal back to the game thread with `Server.NextFrame(...)` before touching players, entities or server state, and re-resolve the player (they may have left). Raise events on the game thread.
