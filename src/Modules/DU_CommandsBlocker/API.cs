using CounterStrikeSharp.API.Core.Capabilities;
using DiscordUtilitiesAPI;

namespace CommandsBlocker;

public partial class CommandsBlocker
{
    private IDiscordUtilitiesAPI? DiscordUtilities { get; set; }

    public override void OnAllPluginsLoaded(bool hotReload)
    {
        GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers += DiscordUtilitiesEventHandler;
        DiscordUtilities!.CheckVersion(ModuleName, ModuleVersion);
        LoadBlockedCommands();
    }

    private IDiscordUtilitiesAPI GetDiscordUtilitiesAPI()
    {
        var DUApi = new PluginCapability<IDiscordUtilitiesAPI>("discord_utilities").Get();
        if (DUApi == null)
        {
            throw new Exception("Couldn't load Discord Utilities plugin");
        }

        DiscordUtilities = DUApi;
        return DUApi;
    }

}