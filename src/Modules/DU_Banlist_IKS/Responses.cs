using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Helpers;

namespace Banlist;

public partial class Banlist
{
    public async Task RespondWithSearchedPlayers(int interactionId, string searchedName)
    {
        var bans = await SearchPlayersByName("sa_bans", searchedName);
        var mutes = await SearchPlayersByName("sa_mutes", searchedName);

        var results = bans.Concat(mutes)
                .GroupBy(x => x.Key)
                .ToDictionary(x => x.Key, y => y.First().Value);

        var replaceVariablesBuilder = new ReplaceVariables.Builder()
        {
            CustomVariables = new()
            {
                { "{VALUE}", searchedName },
                { "{TOTALRESULTS}", results.Count.ToString() }
            }
        };

        if (results == null || results.Count == 0)
        {
            var config = Config.ResponseEmbeds.NoResultsFound;
            var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.NoResultsFound.Content, replaceVariablesBuilder);
            DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, content, Embed, null);
            return;
        }
        else if (results.Count == 1)
        {
            await RespondWithPlayerPunishments(interactionId, results.FirstOrDefault().Key, true);
            return;
        }

        var configFound = Config.ResponseEmbeds.ResultsFound;
        var EmbedFound = DiscordUtilities!.GetEmbedBuilderFromConfig(configFound, replaceVariablesBuilder);
        var contentFound = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ResultsFound.Content, replaceVariablesBuilder);

        var PlayersOptions = new List<Components.InteractiveMenusOptions>();
        foreach (var data in results)
        {
            PlayersOptions.Add(new Components.InteractiveMenusOptions
            {
                Value = data.Key,
                Label = data.Value,
                Description = data.Key
            });
        }
        var OptionsMenu = new List<Components.InteractiveMenusBuilder>();
        OptionsMenu.Add(new Components.InteractiveMenusBuilder
        {
            CustomId = $"banlist_selectplayer",
            Placeholder = Config.MenuTranslations.SelectPlayer,
            MinValues = 1,
            MaxValues = 1,
            Options = PlayersOptions
        });

        var componentsBuilder = new Components.Builder();
        componentsBuilder.InteractiveMenus = OptionsMenu;
        DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, contentFound, EmbedFound, componentsBuilder);
    }

    public async Task RespondWithLastPunishments(int interactionId)
    {
        var result = await GetLastPunishments();

        var replaceVariablesBuilder = new ReplaceVariables.Builder()
        {
            CustomVariables = new()
            {
                { "{TOTALBANS}", result.Item2.ToString() },
                { "{TOTALMUTES}", result.Item4.ToString() },
                { "{TOTALGAGS}", result.Item4.ToString() }
            }
        };

        var config = Config.ResponseEmbeds.LastPunishments;
        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
        var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.Content, replaceVariablesBuilder);

        var componentsBuilder = new Components.Builder();
        var OptionsMenu = new List<Components.InteractiveMenusBuilder>();
        if (result.Item1.Count > 0)
        {
            var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
            foreach (var x in result.Item1)
            {
                var punishmentVariables = new ReplaceVariables.Builder()
                {
                    CustomVariables = new(){
                            { "{BAN_ID}", x.Id.ToString() },
                            { "{BAN_PLAYERNAME}", x.PlayerName },
                            { "{BAN_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{BAN_PLAYERIP}", x.PlayerIP },
                            { "{BAN_ADMINNAME}", x.AdminName },
                            { "{BAN_ADMINSTEAMID}", x.AdminSteamId },
                            { "{BAN_DURATION}", x.Duration.ToString() },
                            { "{BAN_CREATED}", x.Created },
                            { "{BAN_ENDS}", x.Ends },
                            { "{BAN_REASON}", x.Reason },
                            { "{BAN_SERVERID}", x.ServerID.ToString() },
                            { "{BAN_STATUS}", GetStatusTranslation(x.Status) },
                        }
                };
                PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                {
                    Value = x.Id.ToString(),
                    Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_BansMenu.Label, punishmentVariables),
                    Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_BansMenu.Description, punishmentVariables),
                    Emoji = GetStatusEmoji(x.Status),
                });
            }
            OptionsMenu.Add(new Components.InteractiveMenusBuilder
            {
                CustomId = $"banlist_selectban",
                Placeholder = Config.MenuTranslations.SelectBan,
                MinValues = 1,
                MaxValues = 1,
                Options = PunishmentsOptions
            });
        }

        if (result.Item3.Count > 0)
        {
            var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
            foreach (var x in result.Item3)
            {
                var punishmentVariables = new ReplaceVariables.Builder()
                {
                    CustomVariables = new(){
                            { "{MUTE_ID}", x.Id.ToString() },
                            { "{MUTE_PLAYERNAME}", x.PlayerName },
                            { "{MUTE_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{MUTE_ADMINNAME}", x.AdminName },
                            { "{MUTE_ADMINSTEAMID}", x.AdminSteamId },
                            { "{MUTE_DURATION}", x.Duration.ToString() },
                            { "{MUTE_CREATED}", x.Created },
                            { "{MUTE_ENDS}", x.Ends },
                            { "{MUTE_REASON}", x.Reason },
                            { "{MUTE_SERVERID}", x.ServerID.ToString() },
                            { "{MUTE_STATUS}", GetStatusTranslation(x.Status) },
                        }
                };
                PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                {
                    Value = x.Id.ToString(),
                    Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_MutesMenu.Label, punishmentVariables),
                    Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_MutesMenu.Description, punishmentVariables),
                    Emoji = GetStatusEmoji(x.Status),
                });
            }
            OptionsMenu.Add(new Components.InteractiveMenusBuilder
            {
                CustomId = $"banlist_selectmute",
                Placeholder = Config.MenuTranslations.SelectMute,
                MinValues = 1,
                MaxValues = 1,
                Options = PunishmentsOptions
            });
        }

        if (result.Item5.Count > 0)
        {
            var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
            foreach (var x in result.Item5)
            {
                var punishmentVariables = new ReplaceVariables.Builder()
                {
                    CustomVariables = new(){
                            { "{GAG_ID}", x.Id.ToString() },
                            { "{GAG_PLAYERNAME}", x.PlayerName },
                            { "{GAG_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{GAG_ADMINNAME}", x.AdminName },
                            { "{GAG_ADMINSTEAMID}", x.AdminSteamId },
                            { "{GAG_DURATION}", x.Duration.ToString() },
                            { "{GAG_CREATED}", x.Created },
                            { "{GAG_ENDS}", x.Ends },
                            { "{GAG_REASON}", x.Reason },
                            { "{GAG_SERVERID}", x.ServerID.ToString() },
                            { "{GAG_STATUS}", GetStatusTranslation(x.Status) },
                        }
                };
                PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                {
                    Value = x.Id.ToString(),
                    Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_BansMenu.Label, punishmentVariables),
                    Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.LastPunishments.LastPunishments_MutesMenu.Description, punishmentVariables),
                    Emoji = GetStatusEmoji(x.Status),
                });
            }
            OptionsMenu.Add(new Components.InteractiveMenusBuilder
            {
                CustomId = $"banlist_selectmute",
                Placeholder = Config.MenuTranslations.SelectMute,
                MinValues = 1,
                MaxValues = 1,
                Options = PunishmentsOptions
            });
        }

        componentsBuilder.InteractiveMenus = OptionsMenu;
        DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, content, Embed, componentsBuilder);
    }

    public async Task RespondWithBanData(int interactionId, string? banId, bool deleteResponse)
    {
        if (string.IsNullOrEmpty(banId))
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Ban with ID `{banId}` was not found!", null, null, true);
            return;
        }

        var banData = await GetPunishmentData(banId, "iks_bans");
        if (banData == null)
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Ban with ID `{banId}` was not found!", null, null, true);
            return;
        }

        UserData? user = null;
        if (ulong.TryParse(banData.PlayerSteamId, out var steamId) && DiscordUtilities!.GetLinkedPlayers().TryGetValue(steamId, out var userId))
        {
            user = DiscordUtilities.GetUserDataByUserID(userId);
        }

        var replaceVariablesBuilder = new ReplaceVariables.Builder()
        {
            DiscordUser = user != null ? user : null,
            CustomVariables = new()
            {
                { "{BAN_ID}", banData.Id.ToString() },
                { "{BAN_PLAYERNAME}", banData.PlayerName },
                { "{BAN_PLAYERSTEAMID}", banData.PlayerSteamId },
                { "{BAN_PLAYERIP}", banData.PlayerIP },
                { "{BAN_ADMINNAME}", banData.AdminName },
                { "{BAN_ADMINSTEAMID}", banData.AdminSteamId },
                { "{BAN_DURATION}", banData.Duration.ToString() },
                { "{BAN_CREATED}", banData.Created },
                { "{BAN_ENDS}", banData.Ends },
                { "{BAN_REASON}", banData.Reason },
                { "{BAN_SERVERID}", banData.ServerID.ToString() },
                { "{BAN_STATUS}", GetStatusTranslation(banData.Status) },
                { "{BAN_STATUSEMOJI}", GetStatusEmoji(banData.Status) }
            }
        };

        var config = Config.ResponseEmbeds.DisplayBanData;
        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
        var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.DisplayBanData.Content, replaceVariablesBuilder);

        /*var componentsBuilder = new Components.Builder();
        if (banData.Status == Status.ACTIVE)
        {
            var Buttons = new List<Components.InteractiveButtonsBuilder>();
            Buttons.Add(new Components.InteractiveButtonsBuilder
            {
                CustomId = $"banlist_unban_{banData.Id}",
                Label = Config.ResponseEmbeds.DisplayBanData.UnbanButton.Text,
                Color = (Components.ButtonColor)Config.ResponseEmbeds.DisplayBanData.UnbanButton.Color,
                Emoji = Config.ResponseEmbeds.DisplayBanData.UnbanButton.Emoji,
            });
            componentsBuilder.InteractiveButtons = Buttons;
        }*/
        DiscordUtilities.SendRespondMessageToInteraction(interactionId, content, Embed, null, deleteResponse);
    }

    public async Task RespondWithMuteData(int interactionId, string? muteId, bool deleteResponse)
    {
        if (string.IsNullOrEmpty(muteId))
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Mute with ID `{muteId}` was not found!", null, null, true);
            return;
        }

        var muteData = await GetPunishmentData(muteId, "iks_mutes");
        if (muteData == null)
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Mute with ID `{muteId}` was not found!", null, null, true);
            return;
        }

        UserData? user = null;
        if (ulong.TryParse(muteData.PlayerSteamId, out var steamId) && DiscordUtilities!.GetLinkedPlayers().TryGetValue(steamId, out var userId))
        {
            user = DiscordUtilities.GetUserDataByUserID(userId);
        }

        var replaceVariablesBuilder = new ReplaceVariables.Builder()
        {
            DiscordUser = user != null ? user : null,
            CustomVariables = new()
            {
                { "{MUTE_ID}", muteData.Id.ToString() },
                { "{MUTE_PLAYERNAME}", muteData.PlayerName },
                { "{MUTE_PLAYERSTEAMID}", muteData.PlayerSteamId },
                { "{MUTE_ADMINNAME}", muteData.AdminName },
                { "{MUTE_ADMINSTEAMID}", muteData.AdminSteamId },
                { "{MUTE_DURATION}", muteData.Duration.ToString() },
                { "{MUTE_CREATED}", muteData.Created },
                { "{MUTE_ENDS}", muteData.Ends },
                { "{MUTE_REASON}", muteData.Reason },
                { "{MUTE_SERVERID}", muteData.ServerID.ToString() },
                { "{MUTE_STATUS}", GetStatusTranslation(muteData.Status) },
                { "{MUTE_STATUSEMOJI}", GetStatusEmoji(muteData.Status) }
            }
        };

        var config = Config.ResponseEmbeds.DisplayMuteData;
        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
        var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.DisplayMuteData.Content, replaceVariablesBuilder);

        DiscordUtilities.SendRespondMessageToInteraction(interactionId, content, Embed, null, deleteResponse);
    }

    public async Task RespondWithGagData(int interactionId, string? gagId, bool deleteResponse)
    {
        if (string.IsNullOrEmpty(gagId))
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Gag with ID `{gagId}` was not found!", null, null, true);
            return;
        }

        var gagData = await GetPunishmentData(gagId, "iks_gags");
        if (gagData == null)
        {
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, $"> Gag with ID `{gagId}` was not found!", null, null, true);
            return;
        }

        UserData? user = null;
        if (ulong.TryParse(gagData.PlayerSteamId, out var steamId) && DiscordUtilities!.GetLinkedPlayers().TryGetValue(steamId, out var userId))
        {
            user = DiscordUtilities.GetUserDataByUserID(userId);
        }

        var replaceVariablesBuilder = new ReplaceVariables.Builder()
        {
            DiscordUser = user != null ? user : null,
            CustomVariables = new()
            {
                { "{GAG_ID}", gagData.Id.ToString() },
                { "{GAG_PLAYERNAME}", gagData.PlayerName },
                { "{GAG_PLAYERSTEAMID}", gagData.PlayerSteamId },
                { "{GAG_ADMINNAME}", gagData.AdminName },
                { "{GAG_ADMINSTEAMID}", gagData.AdminSteamId },
                { "{GAG_DURATION}", gagData.Duration.ToString() },
                { "{GAG_CREATED}", gagData.Created },
                { "{GAG_ENDS}", gagData.Ends },
                { "{GAG_REASON}", gagData.Reason },
                { "{GAG_SERVERID}", gagData.ServerID.ToString() },
                { "{GAG_STATUS}", GetStatusTranslation(gagData.Status) },
                { "{GAG_STATUSEMOJI}", GetStatusEmoji(gagData.Status) },
            }
        };

        var config = Config.ResponseEmbeds.DisplayGagData;
        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
        var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.DisplayGagData.Content, replaceVariablesBuilder);

        DiscordUtilities.SendRespondMessageToInteraction(interactionId, content, Embed, null, deleteResponse);
    }

    public async Task RespondWithPlayerPunishments(int interactionId, string steamId, bool slashCommand)
    {
        var PlayerPunishments = await GetPlayerPunishments(steamId);
        if (PlayerPunishments.Item1.Count == 0 && PlayerPunishments.Item2.Count == 0)
        {
            var replaceVariablesBuilder = new ReplaceVariables.Builder()
            {
                ServerData = true,
                CustomVariables = new(){
                    { "{STEAMID}", steamId }
                }
            };

            var config = Config.ResponseEmbeds.PlayerHasNoPunishments;
            var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerHasNoPunishments.Content, replaceVariablesBuilder);
            if (slashCommand)
                DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, content, Embed, null);
            else
                DiscordUtilities.SendRespondMessageToInteraction(interactionId, content, Embed, null, true);
        }
        else
        {
            UserData? user = null;
            if (DiscordUtilities!.GetLinkedPlayers().TryGetValue(ulong.Parse(steamId), out var userId))
            {
                user = DiscordUtilities.GetUserDataByUserID(userId);
            }

            var replaceVariablesBuilder = new ReplaceVariables.Builder()
            {
                DiscordUser = user != null ? user : null,
                CustomVariables = new(){
                    { "{STEAMID}", steamId },
                    { "{PLAYERBANS}", PlayerPunishments.Item1.Count.ToString() },
                    { "{PLAYERMUTES}", PlayerPunishments.Item2.Count.ToString() },
                    { "{PLAYERGAGS}", PlayerPunishments.Item3.Count.ToString() }
                }
            };

            var config = Config.ResponseEmbeds.PlayerPunishments;
            var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.Content, replaceVariablesBuilder);

            var componentsBuilder = new Components.Builder();
            var OptionsMenu = new List<Components.InteractiveMenusBuilder>();
            if (PlayerPunishments.Item1.Count > 0)
            {
                var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
                foreach (var x in PlayerPunishments.Item1.Take(25))
                {
                    var punishmentVariables = new ReplaceVariables.Builder()
                    {
                        CustomVariables = new(){
                            { "{BAN_ID}", x.Id.ToString() },
                            { "{BAN_PLAYERNAME}", x.PlayerName },
                            { "{BAN_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{BAN_PLAYERIP}", x.PlayerIP },
                            { "{BAN_ADMINNAME}", x.AdminName },
                            { "{BAN_ADMINSTEAMID}", x.AdminSteamId },
                            { "{BAN_DURATION}", x.Duration.ToString() },
                            { "{BAN_CREATED}", x.Created },
                            { "{BAN_ENDS}", x.Ends },
                            { "{BAN_REASON}", x.Reason },
                            { "{BAN_SERVERID}", x.ServerID.ToString() },
                            { "{BAN_STATUS}", GetStatusTranslation(x.Status) },
                        }
                    };
                    PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                    {
                        Value = x.Id.ToString(),
                        Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_BansMenu.Label, punishmentVariables),
                        Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_BansMenu.Description, punishmentVariables),
                        Emoji = GetStatusEmoji(x.Status),
                    });
                }
                OptionsMenu.Add(new Components.InteractiveMenusBuilder
                {
                    CustomId = $"banlist_selectban",
                    Placeholder = Config.MenuTranslations.SelectBan,
                    MinValues = 1,
                    MaxValues = 1,
                    Options = PunishmentsOptions
                });
            }

            if (PlayerPunishments.Item2.Count > 0)
            {
                var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
                foreach (var x in PlayerPunishments.Item2.Take(25))
                {
                    var punishmentVariables = new ReplaceVariables.Builder()
                    {
                        CustomVariables = new(){
                            { "{MUTE_ID}", x.Id.ToString() },
                            { "{MUTE_PLAYERNAME}", x.PlayerName },
                            { "{MUTE_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{MUTE_ADMINNAME}", x.AdminName },
                            { "{MUTE_ADMINSTEAMID}", x.AdminSteamId },
                            { "{MUTE_DURATION}", x.Duration.ToString() },
                            { "{MUTE_CREATED}", x.Created },
                            { "{MUTE_ENDS}", x.Ends },
                            { "{MUTE_REASON}", x.Reason },
                            { "{MUTE_SERVERID}", x.ServerID.ToString() },
                            { "{MUTE_STATUS}", GetStatusTranslation(x.Status) },
                        }
                    };
                    PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                    {
                        Value = x.Id.ToString(),
                        Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_MutesMenu.Label, punishmentVariables),
                        Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_MutesMenu.Description, punishmentVariables),
                        Emoji = GetStatusEmoji(x.Status),
                    });
                }
                OptionsMenu.Add(new Components.InteractiveMenusBuilder
                {
                    CustomId = $"banlist_selectmute",
                    Placeholder = Config.MenuTranslations.SelectMute,
                    MinValues = 1,
                    MaxValues = 1,
                    Options = PunishmentsOptions
                });
            }

            if (PlayerPunishments.Item3.Count > 0)
            {
                var PunishmentsOptions = new List<Components.InteractiveMenusOptions>();
                foreach (var x in PlayerPunishments.Item3.Take(25))
                {
                    var punishmentVariables = new ReplaceVariables.Builder()
                    {
                        CustomVariables = new(){
                            { "{GAG_ID}", x.Id.ToString() },
                            { "{GAG_PLAYERNAME}", x.PlayerName },
                            { "{GAG_PLAYERSTEAMID}", x.PlayerSteamId },
                            { "{GAG_ADMINNAME}", x.AdminName },
                            { "{GAG_ADMINSTEAMID}", x.AdminSteamId },
                            { "{GAG_DURATION}", x.Duration.ToString() },
                            { "{GAG_CREATED}", x.Created },
                            { "{GAG_ENDS}", x.Ends },
                            { "{GAG_REASON}", x.Reason },
                            { "{GAG_SERVERID}", x.ServerID.ToString() },
                            { "{GAG_STATUS}", GetStatusTranslation(x.Status) },
                        }
                    };
                    PunishmentsOptions.Add(new Components.InteractiveMenusOptions
                    {
                        Value = x.Id.ToString(),
                        Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_GagsMenu.Label, punishmentVariables),
                        Description = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerPunishments.PlayerPunishments_GagsMenu.Description, punishmentVariables),
                        Emoji = GetStatusEmoji(x.Status),
                    });
                }
                OptionsMenu.Add(new Components.InteractiveMenusBuilder
                {
                    CustomId = $"banlist_selectgag",
                    Placeholder = Config.MenuTranslations.SelectMute,
                    MinValues = 1,
                    MaxValues = 1,
                    Options = PunishmentsOptions
                });
            }

            componentsBuilder.InteractiveMenus = OptionsMenu;

            if (slashCommand)
                DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, content, Embed, componentsBuilder);
            else
                DiscordUtilities.SendRespondMessageToInteraction(interactionId, content, Embed, componentsBuilder, true);
        }
    }
}