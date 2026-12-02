
using System.Text.Json;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using DiscordUtilitiesAPI;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;

namespace FaceitRoles
{
    public partial class FaceitRoles : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[DU Addon] Faceit Roles";
        public override string ModuleAuthor => "Nocky (SourceFactory.eu)";
        public override string ModuleVersion => "1.0";
        private IDiscordUtilitiesAPI? DiscordUtilities { get; set; }
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config) { Config = config; }
        private readonly HttpClient client = new HttpClient();
        public override void OnAllPluginsLoaded(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers += DiscordUtilitiesEventHandler;
        }
        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnLinkedUserDataLoaded(CCSPlayerController? player, UserData user)
        {
            if (player != null && player.IsValid)
            {
                _ = GetFaceitLevel(player.SteamID, user);
            }
        }

        public async Task GetFaceitLevel(ulong steamId, UserData user)
        {
            int faceitLevel = -1;
            try
            {
                using (client)
                {
                    string faceitIdUrl = $"https://open.faceit.com/data/v4/players?game=csgo&game_player_id={steamId}";
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Config.FaceitKey}");
                    var response = await client.GetStringAsync(faceitIdUrl);

                    using (JsonDocument statsDoc = JsonDocument.Parse(response))
                    {
                        JsonElement statsRoot = statsDoc.RootElement;

                        if (statsRoot.TryGetProperty("games", out JsonElement gamesElement) &&
                            gamesElement.TryGetProperty("cs2", out JsonElement cs2Element) &&
                            cs2Element.TryGetProperty("skill_level", out JsonElement skillLevelElement))
                        {
                            faceitLevel = skillLevelElement.GetInt32();
                        }
                    }

                    Server.NextFrame(() =>
                    {
                        SetupFaceitRoles(user, faceitLevel);
                    });

                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while loading player's faceit level: {ex.Message}");
            }
        }

        public void SetupFaceitRoles(UserData user, int faceitLevel)
        {
            Config.RanksAndRoles.TryGetValue(faceitLevel.ToString(), out var faceitRoleId);
            if (string.IsNullOrEmpty(faceitRoleId))
                return;

            var rolesToRemove = new List<string>();
            bool addFaceitRole = false;
            foreach (var role in Config.RanksAndRoles.Values)
            {
                if (!ulong.TryParse(role, out var roleId))
                    continue;

                if (roleId.ToString().Equals(faceitRoleId) && !user.RolesIds.Contains(roleId))
                {
                    addFaceitRole = true;
                    continue;
                }
                if (user.RolesIds.Contains(roleId))
                    rolesToRemove.Add(role);
            }

            if (rolesToRemove.Any())
                DiscordUtilities!.RemoveRolesFromUser(user.ID, rolesToRemove);
            if (addFaceitRole)
                DiscordUtilities!.AddRolesToUser(user.ID, new List<string>() { faceitRoleId });
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {
            switch (@event)
            {
                case LinkedUserDataLoaded linkedUserData:
                    OnLinkedUserDataLoaded(linkedUserData.player, linkedUserData.User);
                    break;
                default:
                    break;
            }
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
}