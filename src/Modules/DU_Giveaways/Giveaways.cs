
using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using DiscordUtilitiesAPI;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;

namespace Giveaways
{
    public partial class Giveaways : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Giveaways";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.0.0";
        public Config Config { get; set; } = new Config();
        public void OnConfigParsed(Config config) { Config = config; }

        public Dictionary<string, GiveawaysData> TEST = new Dictionary<string, GiveawaysData>()
        {

        };

        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        public override void Load(bool hotReload)
        {

        }

        private void OnBotLoaded()
        {

        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case BotLoaded:
                    OnBotLoaded();
                    break;
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                default:
                    break;
            }
        }

        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {

        }
    }
}