using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using DiscordUtilitiesAPI;

namespace Banlist;

public partial class Banlist
{
    private IDiscordUtilitiesAPI? DiscordUtilities { get; set; }

    public override void OnAllPluginsLoaded(bool hotReload)
    {
        GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers += DiscordUtilitiesEventHandler;
        DiscordUtilities!.CheckVersion(ModuleName, ModuleVersion);
        _ = LoadServers();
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