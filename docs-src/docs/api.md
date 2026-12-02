# Developer API

Discord Utilities exposes a stable public API so your own CounterStrikeSharp plugin can talk to Discord through the same bot, without touching Discord.Net or the database directly.

## Getting the capability

The API ships as `DiscordUtilitiesAPI.dll` under `shared/`. Reference it with `<Private>false</Private>` so your plugin uses the one shared copy, then resolve the capability:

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
    Keep `<Private>false</Private>` on the project reference. If the DLL is copied into your plugin folder you get a second copy of the type and the capability resolves to null.

## Events

Subscribe to `DiscordUtilitiesEventHandlers` and switch on the event type:

```csharp
private void OnDiscordEvent(object? sender, IDiscordUtilitiesEvent ev)
{
    switch (ev)
    {
        case BotLoaded: /* register slash commands, start timers */ break;
        case InteractionCreated i: /* a user used a slash command or button */ break;
        case CustomMessageReceived m: /* ... */ break;
    }
}
```

Events are raised on the game thread, so you can touch game objects in the handler.

## Threading

The bot and database run on background threads. When your own code calls back into the game from an async path, marshal to the game thread with `Server.NextFrame(...)` and re-resolve the player, since they may have left.

## Capability name

The capability is registered as `discord_utilities`. It is stable and will not be renamed.

Full type by type reference is being written and will land here.
