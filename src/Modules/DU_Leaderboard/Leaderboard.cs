﻿
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Leaderboard
{
    public partial class Leaderboard : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Leaderboard";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.3";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config) { Config = config; }
        public Dictionary<string, ServerData> storedServers = new();

        public void PerformMapStart()
        {
            foreach (var servers in storedServers)
            {
                var topList = servers.Value.TopList;
                foreach (var data in topList)
                {
                    if (!data.Value.AutoLeaderboardUpdate.Enabled)
                        continue;

                    if (string.IsNullOrEmpty(data.Value.AutoLeaderboardUpdate.ChannelID))
                    {
                        DiscordUtilities!.SendConsoleMessage($"Leaderboard message could not be sent because you have not set the Channel ID for the server: '{servers.Key}'", MessageType.Error);
                        continue;
                    }

                    if (string.IsNullOrEmpty(data.Value.AutoLeaderboardUpdate.MessageID))
                    {
                        _ = RespondWithTopPlayers(0, servers.Key, data.Key, true, false);
                    }
                    else
                    {
                        _ = RespondWithTopPlayers(0, servers.Key, data.Key, true, true);
                    }
                }
            }
        }

        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnBotLoaded()
        {
            if (Config.CommandData.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.CommandData.CommandName,
                    Description = Config.CommandData.CommandDescription
                };

                var optionChoices = new List<Commands.SlashCommandOptionChoices>();
                if (storedServers.Count > 1)
                {
                    bool multiple = false;
                    foreach (var server in storedServers)
                    {
                        if (multiple)
                            break;
                        if (server.Value.TopList.Count > 1)
                            multiple = true;
                        /*var choice = new Commands.SlashCommandOptionChoices
                        {
                            Name = server,
                            Value = server
                        };
                        optionChoices.Add(choice);*/
                    }

                    if (multiple)
                    {
                        foreach (var server in storedServers)
                        {
                            var topList = server.Value.TopList;
                            foreach (var data in topList)
                            {
                                var choice = new Commands.SlashCommandOptionChoices
                                {
                                    Name = $"{server.Key} - {data.Key}",
                                    Value = $"multiple_{server.Key};{data.Key}"
                                };
                                optionChoices.Add(choice);
                            }
                        }
                    }
                    else
                    {
                        foreach (var server in storedServers)
                        {
                            var choice = new Commands.SlashCommandOptionChoices
                            {
                                Name = server.Key,
                                Value = server.Key
                            };
                            optionChoices.Add(choice);
                        }
                    }
                }
                else if (storedServers.Count == 1)
                {
                    var topList = storedServers.FirstOrDefault().Value.TopList;
                    if (topList.Count > 1)
                    {
                        foreach (var data in topList)
                        {
                            var choice = new Commands.SlashCommandOptionChoices
                            {
                                Name = $"{storedServers.FirstOrDefault().Key} - {data.Key}",
                                Value = $"multiplesolo_{storedServers.FirstOrDefault().Key};{data.Key}",
                            };
                            optionChoices.Add(choice);
                        }
                    }
                }
                else
                    return;

                var commandOptions = new List<Commands.SlashCommandOptionsData>();
                if (optionChoices.Count() > 0)
                {
                    var optionData = new Commands.SlashCommandOptionsData
                    {
                        Name = Config.CommandData.ServerOptionName,
                        Description = Config.CommandData.ServerOptionDescription,
                        Type = SlashCommandOptionsType.String,
                        Required = true,
                        Choices = optionChoices
                    };
                    commandOptions.Add(optionData);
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

        private void OnSlashCommandExecuted(CommandData command, UserData user)
        {
            if (command.CommandName == Config.CommandData.CommandName)
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);

                var server = command.OptionsData.Where(x => x.Name == Config.CommandData.ServerOptionName).FirstOrDefault();

                if (server == null)
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(command.InteractionId, $"> The selected server is not found!", null, null);
                    return;
                }

                var serverName = server.Value;
                var data = new string[2];
                if (serverName.Contains("multiplesolo_"))
                {
                    data = serverName.Replace("multiplesolo_", "").Split(";");
                }
                else if (serverName.Contains("multiple_"))
                {
                    data = serverName.Replace("multiple_", "").Split(";");
                }

                if (data.Length > 0)
                {
                    if (!storedServers.TryGetValue(data[0], out var serverData))
                    {
                        DiscordUtilities!.SendRespondMessageToInteraction(command.InteractionId, $"> The selected server is not found! (`{data[0]}`)", null, null);
                        return;
                    }
                    _ = RespondWithTopPlayers(command.InteractionId, data[0], data[1], false, false);
                }
                else
                {
                    if (!storedServers.TryGetValue(serverName, out var serverData))
                    {
                        DiscordUtilities!.SendRespondMessageToInteraction(command.InteractionId, $"> The selected server is not found! (`{serverName}`)", null, null);
                        return;
                    }

                    var leaderboardName = serverData.TopList.FirstOrDefault().Key;
                    _ = RespondWithTopPlayers(command.InteractionId, serverName, leaderboardName, false, false);
                }
            }
        }


        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("leaderboard_"))
            {
                var data = interaction.CustomId.Replace("leaderboard_", "").Split(";");
                string server = data[0];
                string topList = data[1];
                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }
                _ = RespondWithTopPlayers(interaction.InteractionId, server, topList, false, false);
            }
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case BotLoaded:
                    OnBotLoaded();
                    break;
                case ServerDataLoaded:
                    PerformMapStart();
                    break;
                case SlashCommandExecuted slashCommand:
                    OnSlashCommandExecuted(slashCommand.Command, slashCommand.User);
                    break;
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                case CustomMessageReceived message:
                    OnCustomMessageReceived(message.CustomID, message.Message);
                    break;
                default:
                    break;
            }
        }

        private void OnCustomMessageReceived(string customId, MessageData message)
        {
            if (customId.Contains("leaderboard_"))
            {
                var data = customId.Replace("leaderboard_", "").Split(";");
                string server = data[0];
                string topList = data[1];
                if (!storedServers.TryGetValue(server, out var serverData))
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Leaderboard Message: 'Server {server} was not found'", MessageType.Error);
                    return;
                }

                if (!serverData.TopList.TryGetValue(topList, out var topListData))
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Leaderboard Message: 'TopList {topList} was not found'", MessageType.Error);
                    return;
                }
                string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_Leaderboard/DU_Leaderboard.json";
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    JObject jsonObject = JObject.Parse(jsonContent);

                    jsonObject["Servers List"]![server]!["TopList"]![topList]!["AutoLeaderboardUpdate"]!["MessageID"] = message.MessageID.ToString();
                    File.WriteAllText(filePath, jsonObject.ToString(Formatting.Indented));

                    DiscordUtilities!.SendConsoleMessage($"Auto Leaderboard Update successfully configured. MessageID has been automatically added ('{message.ChannelID}')", MessageType.Success);
                    topListData.AutoLeaderboardUpdate.MessageID = message.MessageID.ToString();
                    OnBotLoaded();
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Leaderboard Message: '{ex.Message}'", MessageType.Error);
                }
            }
        }

        private void LoadServersList()
        {
            storedServers.Clear();
            string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_Leaderboard/DU_Leaderboard.json";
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
                        DiscordUtilities!.SendConsoleMessage($"A total of '{storedServers.Count} servers' have been loaded for Leaderboard Addon.", MessageType.Success);
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Leaderboard is not found in the config file!", MessageType.Error);
                        throw new Exception("Leaderboard is not found in the config file!");
                    }
                    return;
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Leaderboard configuration: {ex.Message}", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Leaderboard configuration: {ex.Message}");
                }
            }
        }

        public string GetEmojiByPlace(int position, TopListData topList)
        {
            switch (position)
            {
                case 1:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.FirstPlace;
                case 2:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.SecondPlace;
                case 3:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.ThirdPlace;
                case 4:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.FourthPlace;
                case 5:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.FifthPlace;
                case 6:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.SixthPlace;
                case 7:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.SeventhPlace;
                case 8:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.EighthPlace;
                case 9:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.NinthPlace;
                case 10:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.TenthPlace;
                case 11:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.EleventhPlace;
                case 12:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.TwelfthPlace;
                case 13:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.ThirteenthPlace;
                case 14:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.FourteenthPlace;
                case 15:
                    return topList.Embed.PlayersListFormat.PlaceEmotes.FifteenthPlace;
                default:
                    return "";
            }
        }

        public MySqlConnection GetConnection(TopListData topList)
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
            {
                Server = topList.Database.Host,
                Port = (uint)topList.Database.Port,
                UserID = topList.Database.User,
                Database = topList.Database.Database,
                Password = topList.Database.Password,
                Pooling = true
            };
            return new MySqlConnection(builder.ConnectionString);
        }
    }
}