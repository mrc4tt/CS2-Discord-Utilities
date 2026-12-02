
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Modules.Timers;
using DiscordUtilitiesAPI;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json.Serialization;
using System.Text;

namespace ServerStatus
{
    public partial class ServerStatus : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Server Status Plus";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.4";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config)
        {
            Config = config;
        }
        public class AdminButtons
        {
            [JsonPropertyName("Button Color")] public int Color { get; set; } = 1;
            [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = "";
            public List<string>? ExecuteCommands { get; set; }
        }
        public class CustomButtonData
        {
            [JsonPropertyName("Button Text")] public string Text { get; set; } = "";
            [JsonPropertyName("Button URL")] public string URL { get; set; } = "";
            [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = "";
        }

        public Dictionary<string, Dictionary<string, string>> storedServersData = new();
        // IP // Variable // Hodnota variable

        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnBotLoaded()
        {
            if (Config.MethodType == 0 || Config.MethodType == 1)
            {
                if (Config.MultipleMethod.ServerMethod == 1)
                {
                    if (string.IsNullOrEmpty(Config.MultipleMethod.ResponseServer.MessageID))
                        SetupServerStatus_MultipleMethod();
                    else
                    {
                        AddTimer(25.0f, () =>
                        {
                            var variables = DiscordUtilities!.GetServerVariables();
                            var serverIP = variables["{Server.IP}"];
                            var sb = new StringBuilder();
                            foreach (var i in variables)
                                sb.Append($"{i.Key}~{i.Value};");
                            sb.Remove(sb.Length - 1, 1);

                            var eventData = new CustomEventData()
                            {
                                Name = $"serverstatus_{serverIP}",
                                Data = sb.ToString()
                            };
                            DiscordUtilities.CreateCustomEvent(eventData);
                        }, TimerFlags.REPEAT);
                    }
                }
                else
                {
                    AddTimer(25.0f, () =>
                    {
                        var variables = DiscordUtilities!.GetServerVariables();
                        var serverIP = variables["{Server.IP}"];
                        var sb = new StringBuilder();
                        foreach (var i in variables)
                            sb.Append($"{i.Key}~{i.Value};");
                        sb.Remove(sb.Length - 1, 1);

                        var eventData = new CustomEventData()
                        {
                            Name = $"serverstatus_{serverIP}",
                            Data = sb.ToString()
                        };
                        DiscordUtilities.CreateCustomEvent(eventData);
                    }, TimerFlags.REPEAT);
                }
            }

            if (Config.MethodType == 0 || Config.MethodType == 2)
            {
                if (string.IsNullOrEmpty(Config.SingleMethod.MessageID))
                {
                    SetupServerStatus_SingleMethod();
                    return;
                }

                if (Config.SingleMethod.UpdateTimer > 29 && !string.IsNullOrEmpty(Config.SingleMethod.ChannelID))
                {
                    if (DiscordUtilities!.Debug())
                        DiscordUtilities.SendConsoleMessage($"Starting Repeateable Timer ('{Config.SingleMethod.UpdateTimer} secs') for the Server Status update.", MessageType.Debug);

                    AddTimer(Config.SingleMethod.UpdateTimer, () =>
                    {
                        var replaceVariablesBuilder = new ReplaceVariables.Builder
                        {
                            ServerData = true
                        };

                        var config = Config.SingleMethod.ServerStatusEmbed;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                        var content = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Content, replaceVariablesBuilder);

                        var componentsBuilder = new Components.Builder();
                        var linkButtons = new List<Components.LinkButtonsBuilder>();
                        if (Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Enabled)
                        {
                            linkButtons.Add(new Components.LinkButtonsBuilder
                            {
                                Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Text, replaceVariablesBuilder),
                                URL = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.URL, replaceVariablesBuilder),
                                Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Emoji,
                            });
                        }
                        foreach (var button in Config.SingleMethod.ServerStatusEmbed.CustomLinkButtons)
                        {
                            linkButtons.Add(new Components.LinkButtonsBuilder
                            {
                                Label = DiscordUtilities!.ReplaceVariables(button.Text, replaceVariablesBuilder),
                                URL = DiscordUtilities!.ReplaceVariables(button.URL, replaceVariablesBuilder),
                                Emoji = button.Emoji,
                            });
                        }
                        componentsBuilder.LinkButtons = linkButtons;

                        var Buttons = new List<Components.InteractiveButtonsBuilder>();
                        if (Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Enabled)
                        {
                            Buttons.Add(new Components.InteractiveButtonsBuilder
                            {
                                CustomId = $"leaderboard_{Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.ServerName};{Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Type}",
                                Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Text, replaceVariablesBuilder),
                                Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Color,
                                Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Emoji,
                            });
                        }
                        if (Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Enabled)
                        {
                            Buttons.Add(new Components.InteractiveButtonsBuilder
                            {
                                CustomId = "banlist_lastpunishments",
                                Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Text, replaceVariablesBuilder),
                                Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Color,
                                Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Emoji,
                            });
                        }
                        if (Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Enabled)
                        {
                            Buttons.Add(new Components.InteractiveButtonsBuilder
                            {
                                CustomId = $"playerstatsmodal_{Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.ServerName}",
                                Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Text, replaceVariablesBuilder),
                                Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Color,
                                Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Emoji,
                            });
                        }
                        componentsBuilder.InteractiveButtons = Buttons;
                        if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.Enabled)
                        {
                            if (GetPlayersCount() > 0)
                            {
                                var playersList = Utilities.GetPlayers()
                                .Where(p => p.Connected == PlayerConnectedState.PlayerConnected && p.SteamID.ToString().Length == 17 && DiscordUtilities!.IsPlayerDataLoaded(p))
                                .Where(p => DiscordUtilities!.IsPlayerDataLoaded(p))
                                .Select(player =>
                                {
                                    var replaceBuilder = new ReplaceVariables.Builder
                                    {
                                        ServerData = true,
                                        PlayerData = player,
                                    };
                                    return new Components.InteractiveMenusOptions
                                    {
                                        Value = player.AuthorizedSteamID!.SteamId64.ToString(),
                                        Label = DiscordUtilities.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuFormat, replaceBuilder),
                                        Description = string.IsNullOrEmpty(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuDescriptionFormat) ? "" : DiscordUtilities.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuDescriptionFormat, replaceBuilder),
                                    };
                                })
                                .ToList();

                                var playersMenu = new List<Components.InteractiveMenusBuilder>
                                {
                                new Components.InteractiveMenusBuilder
                                {
                                    CustomId = "serverstatus_player",
                                    Placeholder = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.MenuName,
                                    MinValues = 0,
                                    MaxValues = 1,
                                    Options = playersList
                                }
                                };
                                componentsBuilder.InteractiveMenus = playersMenu;
                            }
                        }

                        DiscordUtilities!.UpdateMessage(ulong.Parse(Config.SingleMethod.MessageID), ulong.Parse(Config.SingleMethod.ChannelID), content, embedBuider, componentsBuilder);
                    }, TimerFlags.REPEAT);
                }
            }
        }
        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case CustomEvent customEvent:
                    OnCustomEvent(customEvent.EventData);
                    break;
                case BotLoaded:
                    OnBotLoaded();
                    break;
                case CustomMessageReceived message:
                    OnCustomMessageReceived(message.CustomID, message.Message);
                    break;
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                default:
                    break;
            }
        }

        private void OnCustomEvent(CustomEventData data)
        {
            if (data.Name.Contains("serverstatus_"))
            {
                if (Config.MultipleMethod.ServerMethod == 0)
                    return;

                var variables = data.Data.Trim().Split(";");
                var server = data.Name.Replace("serverstatus_", "").Trim();
                var storedVariables = new Dictionary<string, string>();
                var serverNumber = Config.MultipleMethod.ResponseServer.ServerList[server].Number;

                foreach (var variable in variables)
                {
                    var item = variable.Replace("Server.", $"{serverNumber}.").Split("~");
                    storedVariables[item[0]] = item[1];
                }
                storedServersData[server] = storedVariables;

                var storedVariablesAllServers = new Dictionary<string, string>();
                foreach (var serverVariables in storedServersData.Values)
                {
                    foreach (var item in serverVariables)
                    {
                        storedVariablesAllServers[item.Key] = item.Value;
                    }
                }

                var replaceVariablesBuilder = new ReplaceVariables.Builder
                {
                    CustomVariables = storedVariablesAllServers
                };

                var config = Config.MultipleMethod.ResponseServer.MultipleEmbedFormat;
                var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                var content = DiscordUtilities!.ReplaceVariables(Config.MultipleMethod.ResponseServer.MultipleEmbedFormat.Content, replaceVariablesBuilder);

                var componentsBuilder = new Components.Builder();
                var linkButtons = new List<Components.LinkButtonsBuilder>();
                foreach (var button in Config.MultipleMethod.ResponseServer.MultipleEmbedFormat.CustomLinkButtons)
                {
                    linkButtons.Add(new Components.LinkButtonsBuilder
                    {
                        Label = DiscordUtilities!.ReplaceVariables(button.Text, replaceVariablesBuilder),
                        URL = DiscordUtilities!.ReplaceVariables(button.URL, replaceVariablesBuilder),
                        Emoji = button.Emoji,
                    });
                }
                componentsBuilder.LinkButtons = linkButtons;

                var Options = new List<Components.InteractiveMenusOptions>();
                foreach (var srv in storedServersData)
                {
                    var serverData = Config.MultipleMethod.ResponseServer.ServerList[srv.Key];
                    var menuVariables = new Dictionary<string, string>();
                    foreach (var x in srv.Value)
                    {
                        string name = x.Key.Replace(serverData.Number, "Server");
                        menuVariables[name] = x.Value;
                        //Console.WriteLine($"{x.Key} = {name} : {x.Value}");
                    }
                    var replaceBuilder = new ReplaceVariables.Builder
                    {
                        CustomVariables = menuVariables
                    };

                    Options.Add(new Components.InteractiveMenusOptions
                    {
                        Value = srv.Key,
                        Label = serverData.Name,
                        Description = DiscordUtilities.ReplaceVariables(Config.MultipleMethod.ResponseServer.MultipleEmbedFormat.MenuTranslations.Description, replaceBuilder),
                        Emoji = serverData.Emoji
                    });
                }

                var serversMenu = new List<Components.InteractiveMenusBuilder>
                {
                    new Components.InteractiveMenusBuilder
                    {
                        CustomId = "serverstatus_selectserver",
                        Placeholder = Config.MultipleMethod.ResponseServer.MultipleEmbedFormat.MenuTranslations.Label,
                        MinValues = 1,
                        MaxValues = 1,
                        Options = Options
                    }
                };
                componentsBuilder.InteractiveMenus = serversMenu;

                DiscordUtilities!.UpdateMessage(ulong.Parse(Config.MultipleMethod.ResponseServer.MessageID), ulong.Parse(Config.MultipleMethod.ResponseServer.ChannelID), content, embedBuider, componentsBuilder);
            }
        }

        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (interaction.CustomId.Equals("serverstatus_selectserver"))
            {
                var selectedServer = interaction.SelectedValues.FirstOrDefault()!;
                var serverIP = DiscordUtilities!.GetServerVariables()["{Server.IP}"];
                if (selectedServer == serverIP)
                {
                    var replaceVariablesBuilder = new ReplaceVariables.Builder
                    {
                        ServerData = true
                    };

                    var config = Config.SingleMethod.ServerStatusEmbed;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                    var content = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Content, replaceVariablesBuilder);

                    var componentsBuilder = new Components.Builder();
                    var linkButtons = new List<Components.LinkButtonsBuilder>();
                    if (Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Enabled)
                    {
                        linkButtons.Add(new Components.LinkButtonsBuilder
                        {
                            Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Text, replaceVariablesBuilder),
                            URL = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.URL, replaceVariablesBuilder),
                            Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Emoji,
                        });
                    }
                    foreach (var button in Config.SingleMethod.ServerStatusEmbed.CustomLinkButtons)
                    {
                        linkButtons.Add(new Components.LinkButtonsBuilder
                        {
                            Label = DiscordUtilities!.ReplaceVariables(button.Text, replaceVariablesBuilder),
                            URL = DiscordUtilities!.ReplaceVariables(button.URL, replaceVariablesBuilder),
                            Emoji = button.Emoji,
                        });
                    }
                    componentsBuilder.LinkButtons = linkButtons;

                    var Buttons = new List<Components.InteractiveButtonsBuilder>();
                    if (Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Enabled)
                    {
                        Buttons.Add(new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"leaderboard_{Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.ServerName};{Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Type}",
                            Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Text, replaceVariablesBuilder),
                            Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Color,
                            Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Emoji,
                        });
                    }
                    if (Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Enabled)
                    {
                        Buttons.Add(new Components.InteractiveButtonsBuilder
                        {
                            CustomId = "banlist_lastpunishments",
                            Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Text, replaceVariablesBuilder),
                            Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Color,
                            Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Emoji,
                        });
                    }
                    if (Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Enabled)
                    {
                        Buttons.Add(new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"playerstatsmodal_{Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.ServerName}",
                            Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Text, replaceVariablesBuilder),
                            Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Color,
                            Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Emoji,
                        });
                    }
                    componentsBuilder.InteractiveButtons = Buttons;
                    if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.Enabled)
                    {
                        if (GetPlayersCount() > 0)
                        {
                            var playersList = Utilities.GetPlayers()
                            .Where(p => p.Connected == PlayerConnectedState.PlayerConnected && p.SteamID.ToString().Length == 17 && DiscordUtilities!.IsPlayerDataLoaded(p))
                            .Where(p => DiscordUtilities!.IsPlayerDataLoaded(p))
                            .Select(player =>
                            {
                                var replaceBuilder = new ReplaceVariables.Builder
                                {
                                    ServerData = true,
                                    PlayerData = player,
                                };
                                return new Components.InteractiveMenusOptions
                                {
                                    Value = player.AuthorizedSteamID!.SteamId64.ToString(),
                                    Label = DiscordUtilities.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuFormat, replaceBuilder),
                                    Description = string.IsNullOrEmpty(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuDescriptionFormat) ? "" : DiscordUtilities.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuDescriptionFormat, replaceBuilder),
                                };
                            })
                            .ToList();

                            var playersMenu = new List<Components.InteractiveMenusBuilder>
                                {
                                new Components.InteractiveMenusBuilder
                                {
                                    CustomId = "serverstatus_player",
                                    Placeholder = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.MenuName,
                                    MinValues = 0,
                                    MaxValues = 1,
                                    Options = playersList
                                }
                                };
                            componentsBuilder.InteractiveMenus = playersMenu;
                        }
                    }
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, componentsBuilder);
                }
            }
            else if (interaction.CustomId.Contains("serverstatus_button_"))
            {
                var customId = interaction.CustomId.Replace("serverstatus_button_", "");
                string[] buttonData = customId.Split(':');

                if (buttonData[2].Equals(Config.SingleMethod.MessageID))
                {
                    if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.AdminButtons.TryGetValue(buttonData[0], out var button))
                    {
                        var player = GetPlayerBySteamId(ulong.Parse(buttonData[1]));
                        if (player == null)
                        {
                            var config = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuNotFoundEmbed;
                            DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuNotFoundEmbed.Content, DiscordUtilities!.GetEmbedBuilderFromConfig(config), null);
                            return;
                        }
                        var replaceVariablesBuilder = new ReplaceVariables.Builder
                        {
                            ServerData = true,
                            PlayerData = player
                        };
                        string sentCommands = "";
                        int cmds = 0;
                        if (button.ExecuteCommands != null && button.ExecuteCommands.Count > 0)
                        {
                            foreach (var cmd in button.ExecuteCommands)
                            {
                                var replacedCmd = DiscordUtilities!.ReplaceVariables(cmd, replaceVariablesBuilder);
                                Server.ExecuteCommand(replacedCmd);
                                if (string.IsNullOrEmpty(sentCommands))
                                    sentCommands = $"`{replacedCmd}`";
                                else
                                    sentCommands = $"{sentCommands}, `{replacedCmd}`";
                                cmds++;
                            }
                        }
                        replaceVariablesBuilder = new ReplaceVariables.Builder
                        {
                            ServerData = true,
                            CustomVariables = new Dictionary<string, string>{
                                { "{COMMANDS}", sentCommands },
                                { "{COMMANDSCOUNT}", cmds.ToString() }
                            },
                        };
                        var cfg = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuCommandsSentEmbed;
                        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(cfg, replaceVariablesBuilder);
                        var content = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuCommandsSentEmbed.Content, replaceVariablesBuilder);
                        DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, null);
                    }
                }
            }
            else if (interaction.CustomId.Equals("serverstatus_player"))
            {
                var selectedPlayer = interaction.SelectedValues.FirstOrDefault();
                var player = GetPlayerBySteamId(ulong.Parse(selectedPlayer!));

                if (player == null)
                {
                    var config = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuNotFoundEmbed;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config);
                    DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuNotFoundEmbed.Content, embedBuider, null);
                    return;
                }

                var replaceVariablesBuilder = new ReplaceVariables.Builder
                {
                    ServerData = true,
                    PlayerData = player
                };

                if (!string.IsNullOrEmpty(Config.SingleMethod.RoleId))
                {
                    var requiredRoles = Config.SingleMethod.RoleId.Trim().Split(',').ToList();
                    if (requiredRoles != null && requiredRoles.Count > 0)
                    {
                        bool hasPermission = requiredRoles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                        if (!hasPermission)
                        {
                            var componentsBuilder2 = new Components.Builder();
                            var buttons2 = new List<Components.InteractiveButtonsBuilder>();

                            if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Enabled)
                            {
                                buttons2.Add(
                                    new Components.InteractiveButtonsBuilder
                                    {
                                        CustomId = $"playerstatssearch_{Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.ServerName}:{player.SteamID}",
                                        Label = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Text,
                                        Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Color,
                                        Emoji = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Emoji,
                                    }
                                );
                            }
                            componentsBuilder2.InteractiveButtons = buttons2;
                            var config = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuRespondEmbed;
                            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                            var content = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuRespondEmbed.Content, replaceVariablesBuilder);
                            DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, componentsBuilder2);
                            return;
                        }
                    }
                }


                var configAdmin = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed;
                var embedBuiderAdmin = DiscordUtilities!.GetEmbedBuilderFromConfig(configAdmin, replaceVariablesBuilder);
                var contentAdmin = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.Content, replaceVariablesBuilder);

                var componentsBuilder = new Components.Builder();
                var buttons = new List<Components.InteractiveButtonsBuilder>();

                if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Enabled)
                {
                    buttons.Add(
                        new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"playerstatssearch_{Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.ServerName}:{player.SteamID}",
                            Label = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Text,
                            Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Color,
                            Emoji = Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.PlayerStatsButton.Emoji,
                        }
                    );
                }
                if (Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.AdminButtons.Count > 0)
                {
                    foreach (var btn in Config.SingleMethod.ServerStatusEmbed.PlayersMenu.PlayersMenuAdminRespondEmbed.AdminButtons)
                    {
                        var newButton = new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"serverstatus_button_{btn.Key}:{player.AuthorizedSteamID!.SteamId64}:{interaction.MessageId}",
                            Label = btn.Key,
                            Color = (Components.ButtonColor)btn.Value.Color,
                            Emoji = btn.Value.Emoji,
                        };
                        buttons.Add(newButton);
                    }
                }
                componentsBuilder.InteractiveButtons = buttons;
                DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, contentAdmin, embedBuiderAdmin, componentsBuilder);
            }
        }

        public CCSPlayerController? GetPlayerBySteamId(ulong steamid)
        {
            return Utilities.GetPlayers().Where(p => p.Connected == PlayerConnectedState.PlayerConnected && p.SteamID.ToString().Length == 17 && DiscordUtilities!.IsPlayerDataLoaded(p) && p.AuthorizedSteamID!.SteamId64 == steamid).FirstOrDefault();
        }

        private void OnCustomMessageReceived(string customId, MessageData message)
        {
            if (customId.Equals("serverstatus_single"))
            {
                string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_ServerStatusPlus/DU_ServerStatusPlus.json";
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    JObject jsonObject = JObject.Parse(jsonContent);

                    jsonObject["Single Method (2)"]!["Message ID"] = message.MessageID.ToString();
                    File.WriteAllText(filePath, jsonObject.ToString(Formatting.Indented));

                    DiscordUtilities!.SendConsoleMessage($"Server Status successfully configured. Message ID has been automatically added ('{message.ChannelID}') (Single Method)", MessageType.Success);
                    Config.SingleMethod.MessageID = message.MessageID.ToString();
                    OnBotLoaded();
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Server Status Message: '{ex.Message}' (Single Method)", MessageType.Error);
                }
            }
            else if (customId.Equals("serverstatus_multiple"))
            {
                string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_ServerStatusPlus/DU_ServerStatusPlus.json";
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    JObject jsonObject = JObject.Parse(jsonContent);

                    jsonObject["Multiple Method (1)"]!["Response Server"]!["Message ID"] = message.MessageID.ToString();
                    File.WriteAllText(filePath, jsonObject.ToString(Formatting.Indented));

                    DiscordUtilities!.SendConsoleMessage($"Server Status successfully configured. Message ID has been automatically added ('{message.ChannelID}') (Mupltiple Method)", MessageType.Success);
                    Config.MultipleMethod.ResponseServer.MessageID = message.MessageID.ToString();
                    OnBotLoaded();
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Server Status Message: '{ex.Message}' (Multiple Method)", MessageType.Error);
                }
            }
        }

        public void SetupServerStatus_MultipleMethod()
        {
            if (string.IsNullOrEmpty(Config.MultipleMethod.ResponseServer.ChannelID))
            {
                DiscordUtilities!.SendConsoleMessage("Server Status cannot be sent because you have not set the Channel ID (Multiple Method)", MessageType.Error);
                return;
            }

            DiscordUtilities!.SendCustomMessageToChannel("serverstatus_multiple", ulong.Parse(Config.MultipleMethod.ResponseServer.ChannelID), "> Your Server Status will be set within 5 minutes! Wait until your response server receives data from all servers on which you are using the Server Status plugin and then it will be displayed in this message.", null, null);
        }

        public void SetupServerStatus_SingleMethod()
        {
            if (string.IsNullOrEmpty(Config.SingleMethod.ChannelID))
            {
                DiscordUtilities!.SendConsoleMessage("Server Status cannot be sent because you have not set the Channel ID (Single Method)", MessageType.Error);
                return;
            }
            if (Config.SingleMethod.UpdateTimer < 30)
            {
                DiscordUtilities!.SendConsoleMessage("You do not have Server Status enabled! The minimum value of Update Time must be more than 30. (Single Method)", MessageType.Error);
                return;
            }

            var replaceVariablesBuilder = new ReplaceVariables.Builder
            {
                ServerData = true
            };

            var config = Config.SingleMethod.ServerStatusEmbed;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Content, replaceVariablesBuilder);

            var componentsBuilder = new Components.Builder();
            if (Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Enabled)
            {
                var linkButton = new List<Components.LinkButtonsBuilder>
                {
                    new Components.LinkButtonsBuilder
                    {
                        Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Text, replaceVariablesBuilder),
                        URL = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.URL, replaceVariablesBuilder),
                        Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.JoinButton.Emoji,
                    }
                };
                componentsBuilder.LinkButtons = linkButton;
            }
            var Buttons = new List<Components.InteractiveButtonsBuilder>();
            if (Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Enabled)
            {
                Buttons.Add(new Components.InteractiveButtonsBuilder
                {
                    CustomId = $"leaderboard_{Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.ServerName}",
                    Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Text, replaceVariablesBuilder),
                    Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Color,
                    Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.LeaderboardButton.Emoji,
                });
            }
            if (Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Enabled)
            {
                Buttons.Add(new Components.InteractiveButtonsBuilder
                {
                    CustomId = "banlist_lastpunishments",
                    Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Text, replaceVariablesBuilder),
                    Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Color,
                    Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.BanlistButton.Emoji,
                });
            }
            if (Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Enabled)
            {
                Buttons.Add(new Components.InteractiveButtonsBuilder
                {
                    CustomId = $"playerstatsmodal_{Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.ServerName}",
                    Label = DiscordUtilities!.ReplaceVariables(Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Text, replaceVariablesBuilder),
                    Color = (Components.ButtonColor)Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Color,
                    Emoji = Config.SingleMethod.ServerStatusEmbed.Buttons.PlayerStatsButton.Emoji,
                });
            }
            componentsBuilder.InteractiveButtons = Buttons;

            DiscordUtilities!.SendCustomMessageToChannel("serverstatus_single", ulong.Parse(Config.SingleMethod.ChannelID), content, embedBuider, componentsBuilder);
        }

        public int GetPlayersCount()
        {
            return Utilities.GetPlayers().Where(p => p.Connected == PlayerConnectedState.PlayerConnected && p.SteamID.ToString().Length == 17 && DiscordUtilities!.IsPlayerDataLoaded(p)).Count();
        }
    }
}