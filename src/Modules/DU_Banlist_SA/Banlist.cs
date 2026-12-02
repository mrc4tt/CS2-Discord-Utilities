
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using DiscordUtilitiesAPI;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;

namespace Banlist
{
    public partial class Banlist : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Banlist (SimpleAdmin)";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.0";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config)
        {
            Config = config;
        }

        public enum Status
        {
            ACTIVE,
            UNBANNED,
            EXPIRED
        }

        public enum MuteType
        {
            GAG,
            MUTE,
            SILENCE
        }

        public class BanData
        {
            public required int Id { get; set; }
            public required string PlayerName { get; set; }
            public required string PlayerSteamId { get; set; }
            public required string PlayerIP { get; set; }
            public required string AdminName { get; set; }
            public required string AdminSteamId { get; set; }
            public required string Duration { get; set; }
            public required string Created { get; set; }
            public required string Ends { get; set; }
            public required string Reason { get; set; }
            public required string ServerName { get; set; }
            public required int UnbanId { get; set; }
            public required Status Status { get; set; }
            public MuteType MuteType { get; set; } // Only for mutes
        }

        public Dictionary<string, string> AdminsList = new();
        public Dictionary<int, string> ServersList = new();

        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (interaction.CustomId.Equals("banlist_lastpunishments"))
            {
                if (Config.BanlistCommand.Roles.Count > 0)
                {
                    bool hasPermission = Config.BanlistCommand.Roles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                    if (!hasPermission)
                    {
                        var config = Config.ResponseEmbeds.MissingPermissions;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                        string content = Config.ResponseEmbeds.MissingPermissions.Content;
                        DiscordUtilities.SendRespondMessageToSlashCommand(interaction.InteractionId, content, embedBuider, null);
                        return;
                    }
                }

                _ = RespondWithLastPunishments(interaction.InteractionId);
            }
            else if (interaction.CustomId.Equals("banlist_selectban"))
            {
                var banId = interaction.SelectedValues.FirstOrDefault();
                _ = RespondWithBanData(interaction.InteractionId, banId, false);
            }
            else if (interaction.CustomId.Equals("banlist_selectmute"))
            {
                var muteId = interaction.SelectedValues.FirstOrDefault();
                _ = RespondWithMuteData(interaction.InteractionId, muteId, false);
            }
            else if (interaction.CustomId.Equals("banlist_selectplayer"))
            {
                var steamId = interaction.SelectedValues.FirstOrDefault();
                if (string.IsNullOrEmpty(steamId))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, "> Invalid SteamID!", null, null);
                    return;
                }
                _ = RespondWithPlayerPunishments(interaction.InteractionId, steamId, false);
            }
            else if (interaction.CustomId.Contains("banlist_report_"))
            {
                if (Config.PunishmentsCommand.Roles.Count > 0)
                {
                    bool hasPermission = Config.PunishmentsCommand.Roles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                    if (!hasPermission)
                    {
                        var config = Config.ResponseEmbeds.MissingPermissions;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                        string content = Config.ResponseEmbeds.MissingPermissions.Content;
                        DiscordUtilities.SendRespondMessageToSlashCommand(interaction.InteractionId, content, embedBuider, null);
                        return;
                    }
                }

                var steamId = interaction.CustomId.Replace("banlist_report_", "");
                if (string.IsNullOrEmpty(steamId))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, "> Invalid SteamID!", null, null);
                    return;
                }
                _ = RespondWithPlayerPunishments(interaction.InteractionId, steamId, true);
            }
        }

        private void OnSlashCommandExecuted(CommandData command, UserData user)
        {
            if (command.CommandName == Config.BanlistCommand.Name)
            {
                if (Config.BanlistCommand.Roles.Count > 0)
                {
                    bool hasPermission = Config.BanlistCommand.Roles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                    if (!hasPermission)
                    {
                        var config = Config.ResponseEmbeds.MissingPermissions;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                        string content = Config.ResponseEmbeds.MissingPermissions.Content;
                        DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, content, embedBuider, null);
                        return;
                    }
                }

                _ = RespondWithLastPunishments(command.InteractionId);
            }
            else if (command.CommandName == Config.PunishmentsCommand.Name)
            {
                if (Config.PunishmentsCommand.Roles.Count > 0)
                {
                    bool hasPermission = Config.PunishmentsCommand.Roles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                    if (!hasPermission)
                    {
                        var config = Config.ResponseEmbeds.MissingPermissions;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                        string content = Config.ResponseEmbeds.MissingPermissions.Content;
                        DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, content, embedBuider, null);
                        return;
                    }
                }

                var SearchName = command.OptionsData.Where(x => x.Name == Config.PunishmentsCommand.SearchCommandNameOption.Name).FirstOrDefault();
                var SearchDiscordUser = command.OptionsData.Where(x => x.Name == Config.PunishmentsCommand.SearchCommandDiscordUserOption.Name).FirstOrDefault();
                var SearchSteamId = command.OptionsData.Where(x => x.Name == Config.PunishmentsCommand.SearchCommandSteamdIdOption.Name).FirstOrDefault();

                if (SearchSteamId != null && !string.IsNullOrEmpty(SearchSteamId.Value))
                {
                    _ = RespondWithPlayerPunishments(command.InteractionId, SearchSteamId.Value, true);
                }
                else if (SearchName != null && !string.IsNullOrEmpty(SearchName.Value))
                {
                    if (SearchName.Value.Length < 4)
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, "> The name must have 3 or more characters!", null, null);
                        return;
                    }
                    _ = RespondWithSearchedPlayers(command.InteractionId, SearchName.Value);
                }
                else if (SearchDiscordUser != null)
                {
                    if (string.IsNullOrEmpty(SearchDiscordUser.Value) || !ulong.TryParse(SearchDiscordUser.Value, out var userId))
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, $"> Invalid User!", null, null, true);
                        return;
                    }

                    var linkedPlayers = DiscordUtilities!.GetLinkedPlayers();
                    if (linkedPlayers.ContainsValue(userId))
                    {
                        var steamId = linkedPlayers.FirstOrDefault(x => x.Value == userId).Key.ToString();
                        _ = RespondWithPlayerPunishments(command.InteractionId, steamId, true);
                    }
                    else
                    {
                        var targetUser = DiscordUtilities.GetUserDataByUserID(userId);
                        var replaceVariablesBuilder = new ReplaceVariables.Builder()
                        {
                            DiscordUser = targetUser,
                        };
                        var config = Config.ResponseEmbeds.PlayerIsNotLinked;
                        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                        var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.PlayerIsNotLinked.Content, replaceVariablesBuilder);
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, content, Embed, null, true);
                        return;
                    }
                }
                else
                {
                    var config = Config.ResponseEmbeds.InvalidFormat;
                    var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                    DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, Config.ResponseEmbeds.InvalidFormat.Content, Embed, null, true);
                    return;
                }
            }
        }

        private void OnBotLoaded()
        {
            if (Config.BanlistCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.BanlistCommand.Name,
                    Description = Config.BanlistCommand.Description
                };

                var command = new Commands.Builder
                {
                    commandData = commandData
                };

                if (DiscordUtilities != null)
                    DiscordUtilities.RegisterNewSlashCommand(command);
            }

            if (Config.PunishmentsCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.PunishmentsCommand.Name,
                    Description = Config.PunishmentsCommand.Description
                };

                var commandOptions = new List<Commands.SlashCommandOptionsData>();
                if (Config.PunishmentsCommand.SearchCommandNameOption.Enabled)
                {
                    commandOptions.Add(new Commands.SlashCommandOptionsData
                    {
                        Name = Config.PunishmentsCommand.SearchCommandNameOption.Name,
                        Description = Config.PunishmentsCommand.SearchCommandNameOption.Description,
                        Type = SlashCommandOptionsType.String,
                        Required = false
                    });
                }

                if (Config.PunishmentsCommand.SearchCommandSteamdIdOption.Enabled)
                {
                    commandOptions.Add(new Commands.SlashCommandOptionsData
                    {
                        Name = Config.PunishmentsCommand.SearchCommandSteamdIdOption.Name,
                        Description = Config.PunishmentsCommand.SearchCommandSteamdIdOption.Description,
                        Type = SlashCommandOptionsType.String,
                        Required = false
                    });
                }

                if (Config.PunishmentsCommand.SearchCommandDiscordUserOption.Enabled)
                {
                    commandOptions.Add(new Commands.SlashCommandOptionsData
                    {
                        Name = Config.PunishmentsCommand.SearchCommandDiscordUserOption.Name,
                        Description = Config.PunishmentsCommand.SearchCommandDiscordUserOption.Description,
                        Type = SlashCommandOptionsType.User,
                        Required = false
                    });
                }

                if (commandOptions.Count == 0)
                {
                    DiscordUtilities!.SendConsoleMessage($"Slash command '{Config.PunishmentsCommand.Name}' could not be created because you do not have at least one of the options (Name/SteamID/Discord User) enabled!", MessageType.Error);
                    return;
                }

                var command = new Commands.Builder
                {
                    commandData = commandData,
                    commandOptions = commandOptions
                };

                if (DiscordUtilities != null)
                    DiscordUtilities.RegisterNewSlashCommand(command);
            }
        }

        private string GetStatusTranslation(Status status)
        {
            switch (status)
            {
                case Status.ACTIVE:
                    return Config.MenuTranslations.Active;
                case Status.UNBANNED:
                    return Config.MenuTranslations.Unbanned;
                case Status.EXPIRED:
                    return Config.MenuTranslations.Expired;
                default:
                    return "UNKNOWN";
            }
        }

        private string GetMuteTypeTranslation(MuteType type)
        {
            switch (type)
            {
                case MuteType.GAG:
                    return Config.MenuTranslations.Gag;
                case MuteType.SILENCE:
                    return Config.MenuTranslations.Silence;
                case MuteType.MUTE:
                    return Config.MenuTranslations.Mute;
                default:
                    return "UNKNOWN";
            }
        }

        private string GetMuteTypeEmoji(MuteType type)
        {
            switch (type)
            {
                case MuteType.GAG:
                    return Config.MuteTypeEmoji.Gag;
                case MuteType.SILENCE:
                    return Config.MuteTypeEmoji.Silence;
                case MuteType.MUTE:
                    return Config.MuteTypeEmoji.Mute;
                default:
                    return "UNKNOWN";
            }
        }

        private string GetStatusEmoji(Status status)
        {
            switch (status)
            {
                case Status.ACTIVE:
                    return Config.StatusEmoji.Active;
                case Status.UNBANNED:
                    return Config.StatusEmoji.Unbanned;
                case Status.EXPIRED:
                    return Config.StatusEmoji.Expired;
                default:
                    return "";
            }
        }

        private string GetPunishmentDuration(int duration)
        {
            if (duration < 60)
            {
                return $"{duration} {Config.MenuTranslations.Minutes}";
            }
            else if (duration < 1440)
            {
                var hours = duration / 60.0;
                return $"{hours} {Config.MenuTranslations.Hours}";
            }
            else
            {
                var days = duration / 1440.0;
                return $"{days} {Config.MenuTranslations.Days}";
            }
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case BotLoaded:
                    OnBotLoaded();
                    break;
                case SlashCommandExecuted command:
                    OnSlashCommandExecuted(command.Command, command.User);
                    break;
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                default:
                    break;
            }
        }
    }
}