
using System.Text.Json.Serialization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;
using Newtonsoft.Json;

namespace PlayerStats
{
    public partial class PlayerStats : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Player Stats";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.3";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config) { Config = config; }
        public class ServerData
        {
            public required DatabaseData Database { get; set; }
            //public required string SteamIdColumn { get; set; }
            //public required string NameColumn { get; set; }
            public required Dictionary<string, TablesData> Tables { get; set; }
        }

        public class TablesData
        {
            public required string SteamIdColumn { get; set; }
            public required string NameColumn { get; set; }
            public List<string> StoredData { get; set; } = new();
            public Dictionary<string, List<string>> StoredDataJSON { get; set; } = new();
            public Dictionary<string, Dictionary<string, List<string>>> StoredDataMultipleLines { get; set; } = new();
        }


        public class DatabaseData
        {
            [JsonPropertyName("Host")] public string Host { get; set; } = "";
            [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
            [JsonPropertyName("User")] public string User { get; set; } = "";
            [JsonPropertyName("Database")] public string Database { get; set; } = "";
            [JsonPropertyName("Password")] public string Password { get; set; } = "";
        }

        public static Dictionary<string, ServerData> storedServers = new();
        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnBotLoaded()
        {
            var commandData = new Commands.SlashCommandData
            {
                Name = Config.Command.CommandName,
                Description = Config.Command.CommandDescription
            };

            var optionChoices = new List<Commands.SlashCommandOptionChoices>();
            if (storedServers.Count() > 1)
            {
                foreach (var server in storedServers.Keys)
                {
                    var choice = new Commands.SlashCommandOptionChoices
                    {
                        Name = server,
                        Value = server
                    };
                    optionChoices.Add(choice);
                }
            }

            var commandOptions = new List<Commands.SlashCommandOptionsData>();
            if (optionChoices.Count() > 0)
            {
                var optionData = new Commands.SlashCommandOptionsData
                {
                    Name = Config.Command.ServerOptionName,
                    Description = Config.Command.ServerOptionDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                };
                commandOptions.Add(optionData);
            }

            if (Config.Command.SearchCommandNameOption.Enabled)
            {
                commandOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.Command.SearchCommandNameOption.Name,
                    Description = Config.Command.SearchCommandNameOption.Description,
                    Type = SlashCommandOptionsType.String,
                    Required = false
                });
            }

            if (Config.Command.SearchCommandSteamdIdOption.Enabled)
            {
                commandOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.Command.SearchCommandSteamdIdOption.Name,
                    Description = Config.Command.SearchCommandSteamdIdOption.Description,
                    Type = SlashCommandOptionsType.String,
                    Required = false
                });
            }

            if (Config.Command.SearchCommandDiscordUserOption.Enabled)
            {
                commandOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.Command.SearchCommandDiscordUserOption.Name,
                    Description = Config.Command.SearchCommandDiscordUserOption.Description,
                    Type = SlashCommandOptionsType.User,
                    Required = false
                });
            }

            var command = new Commands.Builder
            {
                commandData = commandData,
                commandOptions = commandOptions
            };

            if (DiscordUtilities != null)
                DiscordUtilities.RegisterNewSlashCommand(command);
        }

        private void OnSlashCommandExecuted(CommandData command, UserData user)
        {
            if (command.CommandName == Config.Command.CommandName)
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);


                var Server = command.OptionsData.Where(x => x.Name == Config.Command.ServerOptionName).FirstOrDefault();
                if (Server == null || string.IsNullOrEmpty(Server.Value) || !storedServers.ContainsKey(Server.Value))
                {
                    DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, "> Server was not found!", null, null);
                    return;
                }

                var SearchName = command.OptionsData.Where(x => x.Name == Config.Command.SearchCommandNameOption.Name).FirstOrDefault();
                var SearchSteamId = command.OptionsData.Where(x => x.Name == Config.Command.SearchCommandSteamdIdOption.Name).FirstOrDefault();
                var SearchDiscordUser = command.OptionsData.Where(x => x.Name == Config.Command.SearchCommandDiscordUserOption.Name).FirstOrDefault();

                if (SearchSteamId != null && !string.IsNullOrEmpty(SearchSteamId.Value))
                {
                    _ = RespondWithStatsBySteamID(SearchSteamId.Value, Server.Value, command.InteractionId, false);
                }
                else if (SearchName != null && !string.IsNullOrEmpty(SearchName.Value))
                {
                    if (SearchName.Value.Length < 4)
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, "> The name must have 3 or more characters!", null, null);
                        return;
                    }
                    _ = RespondWithSearchedPlayersByName(SearchName.Value, Server.Value, command.InteractionId);
                }
                else if (SearchDiscordUser != null)
                {
                    if (string.IsNullOrEmpty(SearchDiscordUser.Value) || !ulong.TryParse(SearchDiscordUser.Value, out var userId))
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, $"> Invalid User!", null, null, true);
                        return;
                    }

                    var linkedPlayers = DiscordUtilities.GetLinkedPlayers();
                    if (linkedPlayers.ContainsValue(userId))
                    {
                        var steamId = linkedPlayers.FirstOrDefault(x => x.Value == userId).Key.ToString();
                        _ = RespondWithStatsBySteamID(steamId.ToString(), Server.Value, command.InteractionId, false);
                    }
                    else
                    {
                        var targetUser = DiscordUtilities.GetUserDataByUserID(userId);
                        var replaceVariablesBuilder = new ReplaceVariables.Builder()
                        {
                            DiscordUser = targetUser,
                        };
                        var config = Config.Embeds.PlayerIsNotLinked;
                        var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                        var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.PlayerIsNotLinked.Content, replaceVariablesBuilder);
                        DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, content, Embed, null, true);
                        return;
                    }
                }
                else
                {
                    var config = Config.Embeds.InvalidFormat;
                    var Embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
                    DiscordUtilities!.SendRespondMessageToSlashCommand(command.InteractionId, Config.Embeds.InvalidFormat.Content, Embed, null, true);
                    return;
                }
            }
        }

        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("playerstats_"))
            {
                var server = interaction.CustomId.Replace("playerstats_", "");
                var selectedSteamId = interaction.SelectedValues.FirstOrDefault();
                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }
                if (string.IsNullOrEmpty(selectedSteamId))
                {
                    var replaceBuilder = new ReplaceVariables.Builder()
                    {
                        CustomVariables = new()
                        {
                            { "{SERVER}", server }
                        }
                    };
                    var config = Config.Embeds.StatsNotFound;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceBuilder);
                    var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsNotFound.Content, replaceBuilder);
                    Server.NextFrame(() =>
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(interaction.InteractionId, content, embedBuider, null, Config.Embeds.StatsNotFound.SilentResponse);
                    });
                    return;
                }

                _ = RespondWithStatsBySteamID(selectedSteamId, server, interaction.InteractionId, true);
            }
            else if (interaction.CustomId.Contains("playerstatssearch_"))
            {
                var data = interaction.CustomId.Replace("playerstatssearch_", "").Trim().Split(':');
                if (!storedServers.ContainsKey(data[0]))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected server is not found! (`{data[0]}`)", null, null);
                    return;
                }

                if (string.IsNullOrEmpty(data[1]))
                {
                    var replaceBuilder = new ReplaceVariables.Builder()
                    {
                        CustomVariables = new()
                        {
                            { "{SERVER}", data[0] }
                        }
                    };
                    var config = Config.Embeds.StatsNotFound;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceBuilder);
                    var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsNotFound.Content, replaceBuilder);
                    Server.NextFrame(() =>
                    {
                        DiscordUtilities!.SendRespondMessageToSlashCommand(interaction.InteractionId, content, embedBuider, null, Config.Embeds.StatsNotFound.SilentResponse);
                    });
                    return;
                }

                _ = RespondWithStatsBySteamID(data[1], data[0], interaction.InteractionId, false);
            }
            else if (interaction.CustomId.Contains("playerstatsmodal_"))
            {
                var server = interaction.CustomId.Replace("playerstatsmodal_", "").Trim();
                if (!storedServers.TryGetValue(server, out var serverData))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }

                var inputs = new List<Modal.ModalInputsBuilder>()
                {
                    new Modal.ModalInputsBuilder
                    {
                        Label = Config.SearchPlayerModal.Label,
                        CustomId = "value",
                        MinLength = Config.SearchPlayerModal.MinLength,
                        MaxLength = Config.SearchPlayerModal.MaxLength,
                        InputStyle = Modal.TextInputStyle.Short,
                        Required = true
                    }
                };

                var modalBuilder = new Modal.Builder()
                {
                    Title = Config.SearchPlayerModal.Name,
                    CustomId = $"playerstats_{server}",
                    ModalInputs = inputs
                };
                DiscordUtilities!.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
            }
        }

        private void OnModalSubmited(ModalData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("playerstats_"))
            {
                var server = interaction.CustomId.Replace("playerstats_", "").Trim();
                var value = interaction.InputValues.FirstOrDefault().Value;

                //_ = LoadDataFromDatabase(value, server, interaction.InteractionId);
                _ = RespondWithSearchedPlayersByName(value, server, interaction.InteractionId);
            }
        }

        public MySqlConnection GetConnection(ServerData serverData)
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
            {
                Server = serverData.Database.Host,
                Port = (uint)serverData.Database.Port,
                UserID = serverData.Database.User,
                Database = serverData.Database.Database,
                Password = serverData.Database.Password,
                Pooling = true
            };

            return new MySqlConnection(builder.ConnectionString);
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case BotLoaded:
                    OnBotLoaded();
                    break;
                case SlashCommandExecuted slashCommand:
                    OnSlashCommandExecuted(slashCommand.Command, slashCommand.User);
                    break;
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                case ModalSubmited modal:
                    OnModalSubmited(modal.ModalData, modal.User);
                    break;
                default:
                    break;
            }
        }

        private void LoadServersList()
        {
            storedServers.Clear();
            string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_PlayerStats/DU_PlayerStats.json";
            if (File.Exists(filePath))
            {
                try
                {
                    var jsonData = File.ReadAllText(filePath);
                    dynamic deserializedJson = JsonConvert.DeserializeObject(jsonData)!;
                    var data = deserializedJson["Servers List"].ToObject<Dictionary<string, ServerData>>();
                    if (data != null)
                    {
                        storedServers = data;
                        DiscordUtilities!.SendConsoleMessage($"A total of '{storedServers.Count} servers' have been loaded for PlayerStats Addon.", MessageType.Success);
                        foreach (var server in storedServers)
                        {
                            var srv = server.Value;
                        }
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Stored Data is not found in the config file!", MessageType.Error);
                        throw new Exception("Stored Data is not found in the config file!");
                    }
                    return;
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Stored Data configuration: '{ex.Message}'", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Stored Data configuration: {ex.Message}");
                }
            }
        }
    }
}
