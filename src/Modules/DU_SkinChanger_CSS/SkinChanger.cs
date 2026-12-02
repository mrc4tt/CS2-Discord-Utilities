
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SkinChanger
{
    public partial class SkinChanger : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Skin Changer (CSS)";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.7";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config) { Config = config; }
        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnBotLoaded()
        {
            var serversOptions = new List<Commands.SlashCommandOptionsData>();
            if (storedServers.Count > 1)
            {
                var serverChoices = new List<Commands.SlashCommandOptionChoices>();
                foreach (var server in storedServers.Keys)
                {
                    var choice = new Commands.SlashCommandOptionChoices
                    {
                        Name = server,
                        Value = server
                    };
                    serverChoices.Add(choice);
                }

                serversOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.WSCommand.ServerName,
                    Description = Config.WSCommand.ServerDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = serverChoices
                });
            }

            if (Config.WSCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.WSCommand.Name,
                    Description = Config.WSCommand.Description
                };

                var optionChoices = new List<Commands.SlashCommandOptionChoices>()
                {
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.Rifles,
                        Value = Config.WSCommand.Categories.Rifles
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.Pistols,
                        Value = Config.WSCommand.Categories.Pistols
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.Heavy,
                        Value = Config.WSCommand.Categories.Heavy
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.SMG,
                        Value = Config.WSCommand.Categories.SMG
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.Knifes,
                        Value = Config.WSCommand.Categories.Knifes
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.WSCommand.Categories.Gloves,
                        Value = Config.WSCommand.Categories.Gloves
                    },
                };

                var newOptions = new List<Commands.SlashCommandOptionsData>();
                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.WSCommand.CategoryName,
                    Description = Config.WSCommand.CategoryDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                optionChoices = new List<Commands.SlashCommandOptionChoices>()
                {
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamT,
                        Value = "2"
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamCT,
                        Value = "3"
                    }
                };

                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.WSCommand.TeamName,
                    Description = Config.WSCommand.TeamDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                var combinedList = serversOptions.Concat(newOptions).ToList();

                var command = new Commands.Builder
                {
                    commandData = commandData,
                    commandOptions = combinedList
                };

                DiscordUtilities!.RegisterNewSlashCommand(command);
            }

            if (Config.KnifesCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.KnifesCommand.Name,
                    Description = Config.KnifesCommand.Description
                };
                var Knifes = KnifesAndGloves.Select(x => x.Key).Where(x => x.Contains("Knife") || x.Contains("Daggers") || x.Contains("Karambit") || x.Contains("Bayonet")).ToList();

                var optionChoices = new List<Commands.SlashCommandOptionChoices>();
                optionChoices.AddRange(Knifes.Select(knife => new Commands.SlashCommandOptionChoices
                {
                    Name = knife,
                    Value = knife
                }));

                var newOptions = new List<Commands.SlashCommandOptionsData>();
                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.KnifesCommand.KnifeName,
                    Description = Config.KnifesCommand.KnifeDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                optionChoices = new List<Commands.SlashCommandOptionChoices>()
                {
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamT,
                        Value = "2"
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamCT,
                        Value = "3"
                    }
                };

                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.KnifesCommand.TeamName,
                    Description = Config.KnifesCommand.TeamDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                var combinedList = serversOptions.Concat(newOptions).ToList();

                var command = new Commands.Builder
                {
                    commandData = commandData,
                    commandOptions = combinedList
                };

                DiscordUtilities!.RegisterNewSlashCommand(command);
            }

            if (Config.GlovesCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.GlovesCommand.Name,
                    Description = Config.GlovesCommand.Description
                };
                var Gloves = KnifesAndGloves.Select(x => x.Key).Where(x => x.Contains("Gloves") || x.Contains("Wraps")).ToList();

                var optionChoices = new List<Commands.SlashCommandOptionChoices>();
                optionChoices.AddRange(Gloves.Select(knife => new Commands.SlashCommandOptionChoices
                {
                    Name = knife,
                    Value = knife
                }));

                var newOptions = new List<Commands.SlashCommandOptionsData>();
                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.GlovesCommand.GlovesName,
                    Description = Config.GlovesCommand.GlovesDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                optionChoices = new List<Commands.SlashCommandOptionChoices>()
                {
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamT,
                        Value = "2"
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.MenuTranslations.TeamCT,
                        Value = "3"
                    }
                };

                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.GlovesCommand.TeamName,
                    Description = Config.GlovesCommand.TeamDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                var combinedList = serversOptions.Concat(newOptions).ToList();

                var command = new Commands.Builder
                {
                    commandData = commandData,
                    commandOptions = combinedList
                };

                DiscordUtilities!.RegisterNewSlashCommand(command);
            }

            if (Config.AgentsCommand.Enabled)
            {
                var commandData = new Commands.SlashCommandData
                {
                    Name = Config.AgentsCommand.Name,
                    Description = Config.AgentsCommand.Description
                };

                var optionChoices = new List<Commands.SlashCommandOptionChoices>()
                {
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.AgentsCommand.TeamT,
                        Value = "2"
                    },
                    new Commands.SlashCommandOptionChoices
                    {
                        Name = Config.AgentsCommand.TeamCT,
                        Value = "3"
                    }
                };

                var newOptions = new List<Commands.SlashCommandOptionsData>();
                newOptions.Add(new Commands.SlashCommandOptionsData
                {
                    Name = Config.AgentsCommand.TeamName,
                    Description = Config.AgentsCommand.TeamDescription,
                    Type = SlashCommandOptionsType.String,
                    Required = true,
                    Choices = optionChoices
                });

                var combinedList = serversOptions.Concat(newOptions).ToList();

                var command = new Commands.Builder
                {
                    commandData = commandData,
                    commandOptions = combinedList
                };

                DiscordUtilities!.RegisterNewSlashCommand(command);
            }
        }

        private void OnSlashCommandExecuted(CommandData command, UserData user)
        {
            var isLinked = DiscordUtilities!.GetLinkedPlayers().ContainsValue(user.ID);

            if (command.CommandName == Config.WSCommand.Name.ToLower())
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);

                if (!isLinked)
                {
                    RespondWithNotLinked(command.InteractionId);
                    return;
                }

                if (!string.IsNullOrEmpty(Config.WSCommand.RequiredRole))
                {
                    var requiredRoles = Config.WSCommand.RequiredRole.Trim().Split(',').ToList();
                    if (requiredRoles != null && requiredRoles.Count > 0)
                    {
                        bool hasPermission = requiredRoles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                        if (!hasPermission)
                        {
                            RespondWithMissingPermissions(command.InteractionId);
                            return;
                        }
                    }
                }

                var options = command.OptionsData;
                string server = "";
                string team = "";
                string category = "";
                foreach (var option in options)
                {
                    if (option.Name == Config.WSCommand.ServerName.ToLower())
                    {
                        server = option.Value;
                    }
                    else if (option.Name == Config.WSCommand.TeamName.ToLower())
                    {
                        team = option.Value;
                    }
                    else if (option.Name == Config.WSCommand.CategoryName.ToLower())
                    {
                        category = option.Value;
                    }
                }
                if (string.IsNullOrEmpty(server))
                    server = storedServers.Keys.FirstOrDefault()!;

                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }

                if (category.Equals(Config.WSCommand.Categories.Rifles))
                    category = "Rifles";
                else if (category.Equals(Config.WSCommand.Categories.Pistols))
                    category = "Pistols";
                else if (category.Equals(Config.WSCommand.Categories.Heavy))
                    category = "Heavy";
                else if (category.Equals(Config.WSCommand.Categories.SMG))
                    category = "SMG";
                else if (category.Equals(Config.WSCommand.Categories.Knifes))
                    category = "Knifes";
                else if (category.Equals(Config.WSCommand.Categories.Gloves))
                    category = "Gloves";
                else
                {
                    DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, $"> The selected category is not found! (`{category}`)", null, null);
                    return;
                }
                RespondWithWeaponsList(command.InteractionId, server, category, team, true);
            }
            else if (command.CommandName == Config.KnifesCommand.Name.ToLower())
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);

                if (!isLinked)
                {
                    RespondWithNotLinked(command.InteractionId);
                    return;
                }

                if (!string.IsNullOrEmpty(Config.KnifesCommand.RequiredRole))
                {
                    var requiredRoles = Config.KnifesCommand.RequiredRole.Trim().Split(',').ToList();
                    if (requiredRoles != null && requiredRoles.Count > 0)
                    {
                        bool hasPermission = requiredRoles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                        if (!hasPermission)
                        {
                            RespondWithMissingPermissions(command.InteractionId);
                            return;
                        }
                    }
                }

                var options = command.OptionsData;
                string server = "";
                string team = "";
                string knife = "";
                foreach (var option in options)
                {
                    if (option.Name == Config.KnifesCommand.ServerName.ToLower())
                    {
                        server = option.Value;
                    }
                    else if (option.Name == Config.KnifesCommand.TeamName.ToLower())
                    {
                        team = option.Value;
                    }
                    else if (option.Name == Config.KnifesCommand.KnifeName.ToLower())
                    {
                        knife = option.Value;
                    }
                }
                if (string.IsNullOrEmpty(server))
                    server = storedServers.Keys.FirstOrDefault()!;

                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }

                RespondWithKnifeOrGlovesSetuped(command.InteractionId, server, knife!, true, user.ID, team!);
            }
            else if (command.CommandName == Config.GlovesCommand.Name.ToLower())
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);

                if (!isLinked)
                {
                    RespondWithNotLinked(command.InteractionId);
                    return;
                }

                if (!string.IsNullOrEmpty(Config.GlovesCommand.RequiredRole))
                {
                    var requiredRoles = Config.GlovesCommand.RequiredRole.Trim().Split(',').ToList();
                    if (requiredRoles != null && requiredRoles.Count > 0)
                    {
                        bool hasPermission = requiredRoles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                        if (!hasPermission)
                        {
                            RespondWithMissingPermissions(command.InteractionId);
                            return;
                        }
                    }
                }

                var options = command.OptionsData;
                string server = "";
                string team = "";
                string gloves = "";
                foreach (var option in options)
                {
                    if (option.Name == Config.GlovesCommand.ServerName.ToLower())
                    {
                        server = option.Value;
                    }
                    else if (option.Name == Config.GlovesCommand.TeamName.ToLower())
                    {
                        team = option.Value;
                    }
                    else if (option.Name == Config.GlovesCommand.GlovesName.ToLower())
                    {
                        gloves = option.Value;
                    }
                }
                if (string.IsNullOrEmpty(server))
                    server = storedServers.Keys.FirstOrDefault()!;

                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }

                RespondWithKnifeOrGlovesSetuped(command.InteractionId, server, gloves, false, user.ID, team);
            }
            else if (command.CommandName == Config.AgentsCommand.Name.ToLower())
            {
                if (DiscordUtilities!.Debug())
                    DiscordUtilities.SendConsoleMessage($"Slash command '{command.CommandName}' has been successfully logged", MessageType.Debug);

                if (!isLinked)
                {
                    RespondWithNotLinked(command.InteractionId);
                    return;
                }

                if (!string.IsNullOrEmpty(Config.AgentsCommand.RequiredRole))
                {
                    var requiredRoles = Config.AgentsCommand.RequiredRole.Trim().Split(',').ToList();
                    if (requiredRoles != null && requiredRoles.Count > 0)
                    {
                        bool hasPermission = requiredRoles.Count(role => user.RolesIds.Contains(ulong.Parse(role))) > 0;
                        if (!hasPermission)
                        {
                            RespondWithMissingPermissions(command.InteractionId);
                            return;
                        }
                    }
                }

                var options = command.OptionsData;
                string server = "";
                string team = "";
                foreach (var option in options)
                {
                    if (option.Name == Config.AgentsCommand.ServerName.ToLower())
                    {
                        server = option.Value;
                    }
                    else if (option.Name == Config.AgentsCommand.TeamName.ToLower())
                    {
                        team = option.Value;
                    }
                }
                if (string.IsNullOrEmpty(server))
                    server = storedServers.Keys.FirstOrDefault()!;

                if (!storedServers.ContainsKey(server))
                {
                    DiscordUtilities.SendRespondMessageToSlashCommand(command.InteractionId, $"> The selected server is not found! (`{server}`)", null, null);
                    return;
                }
                RespondWithAgentsList(command.InteractionId, server, team, 0, true);
            }
        }

        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("sc_w_"))
            {
                var data = new string[3];
                string selectedWeapon;

                if (interaction.CustomId.Contains("sc_w_b_"))
                {
                    data = interaction.CustomId.Replace("sc_w_b_", "").Split(':');
                    selectedWeapon = data[3];
                }
                else
                {
                    data = interaction.CustomId.Replace("sc_w_", "").Split(':');
                    selectedWeapon = interaction.SelectedValues.FirstOrDefault()!;
                }
                RespondWithSkinsList(interaction.InteractionId, selectedWeapon, data, 0);

            }
            else if (interaction.CustomId.Contains("sc_sk_"))
            {
                //string[] data = new string[8];
                var data = interaction.CustomId.Replace("sc_sk_", "").Split(':');
                var selectedSkin = interaction.SelectedValues.FirstOrDefault()!;
                if (selectedSkin.Equals("NextPage"))
                {
                    RespondWithSkinsList(interaction.InteractionId, data[3], data, int.Parse(data[8]) + 1);
                    return;
                }
                else if (selectedSkin.Equals("PreviousPage"))
                {
                    RespondWithSkinsList(interaction.InteractionId, data[3], data, int.Parse(data[8]) - 1);
                    return;
                }

                //data[0] = server
                //data[1] = category
                //data[2] = team 
                //data[3] = weapon name
                //data[4] = wear
                //data[5] = seed
                //data[6] = stattrack 
                //data[7] = tag 
                //data[8] = page 
                RespondWithSkinData(interaction.InteractionId, selectedSkin, data);
            }
            else if (interaction.CustomId.Contains("sc_sw_"))
            {
                var data = interaction.CustomId.Replace("sc_sw_", "").Split(':');
                var selectedWear = interaction.SelectedValues.FirstOrDefault()!;

                var selectedSkin = data[4];
                //data[0] = server
                //data[1] = category
                //data[2] = team 
                //data[3] = weapon name
                data[4] = selectedWear;
                //data[5] = seed
                //data[6] = stattrack 
                //data[7] = tag 

                if (selectedWear.Equals("Custom"))
                {
                    var inputs = new List<Modal.ModalInputsBuilder>()
                    {
                        new Modal.ModalInputsBuilder
                        {
                            Label = Config.MenuTranslations.Float,
                            CustomId = "wear",
                            Placeholder = "Min. 0.0 and Max. 0.8000",
                            MinLength = 3,
                            MaxLength = 6,
                            InputStyle = Modal.TextInputStyle.Short,
                            Required = true
                        }
                    };

                    var modalBuilder = new Modal.Builder()
                    {
                        Title = Config.MenuTranslations.ChangeSkinWear,
                        CustomId = $"modal_wear_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{selectedSkin}:{data[5]}:{data[6]}:{data[7]}",
                        ModalInputs = inputs
                    };
                    DiscordUtilities!.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
                }
                else
                {
                    RespondWithSkinData(interaction.InteractionId, selectedSkin, data);
                }
            }
            else if (interaction.CustomId.Contains("weaponslist_back"))
            {
                var data = interaction.CustomId.Replace("weaponslist_back", "").Split(':');
                RespondWithWeaponsList(interaction.InteractionId, data[0], data[1], data[2], false);
            }
            else if (interaction.CustomId.Contains("sc_cs"))
            {
                var data = interaction.CustomId.Replace("sc_cs", "").Split(':');

                //data[0] = server
                //data[1] = category
                //data[2] = team
                //data[3] = weapon name
                //data[4] = wear
                //data[5] = skin
                //data[6] = stattrack 
                //data[7] = tag 

                var inputs = new List<Modal.ModalInputsBuilder>()
                {
                    new Modal.ModalInputsBuilder
                    {
                        Label = Config.MenuTranslations.Pattern,
                        CustomId = "seed",
                        Placeholder = "Min. 0 and Max. 999",
                        MinLength = 1,
                        MaxLength = 3,
                        InputStyle = Modal.TextInputStyle.Short,
                        Required = true
                    }
                };

                var modalBuilder = new Modal.Builder()
                {
                    Title = Config.MenuTranslations.ChangePattern,
                    CustomId = $"modal_seed_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{data[5]}:{data[6]}:{data[7]}",
                    ModalInputs = inputs
                };
                DiscordUtilities!.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
            }
            else if (interaction.CustomId.Contains("sc_cn_"))
            {
                var data = interaction.CustomId.Replace("sc_cn_", "").Split(':');

                //data[0] = server
                //data[1] = category
                //data[2] = team
                //data[3] = weapon name
                //data[4] = wear
                //data[5] = seed
                //data[6] = stattrack 
                //data[7] = SKIN XX 

                var inputs = new List<Modal.ModalInputsBuilder>()
                {
                    new Modal.ModalInputsBuilder
                    {
                        Label = Config.MenuTranslations.Pattern,
                        CustomId = "nametag",
                        MinLength = 1,
                        MaxLength = 20,
                        InputStyle = Modal.TextInputStyle.Short,
                        Required = true
                    }
                };

                var modalBuilder = new Modal.Builder()
                {
                    Title = Config.MenuTranslations.ChangePattern,
                    CustomId = $"modal_nametag_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{data[5]}:{data[6]}:{data[7]}",
                    ModalInputs = inputs
                };
                DiscordUtilities!.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
            }
            else if (interaction.CustomId.Contains("sc_sr_"))
            {
                var data = interaction.CustomId.Replace("sc_sr_", "").Split(':');
                //data[0] = server
                //data[1] = category
                //data[2] = team
                //data[3] = weapon name
                //data[4] = wear
                //data[5] = seed
                data[6] = int.Parse(data[6]) == 1 ? 0.ToString() : 1.ToString();
                //data[7] = nametag
                var selectedSkin = data[8];

                RespondWithSkinData(interaction.InteractionId, selectedSkin, data);

            }
            else if (interaction.CustomId.Contains("sc_s_"))
            {
                var data = interaction.CustomId.Replace("sc_s_", "").Split(':');
                //CustomId = $"sc_s_{data[2]}:{data[1]}:{data[3]}:{selectedSkin}:{data[0]}:{weaponData.DefIndex}:{data[4]}:{data[5]}:{data[6]}:{data[7]}",
                RespondWithSkinsSetuped(interaction.InteractionId, user.ID, data[0], data[1], data[2], data[3], data[4], data[5], data[6], data[7], data[8], data[9]);
            }
            else if (interaction.CustomId.Contains("sc_a_"))
            {
                string[] data = new string[3];
                data = interaction.CustomId.Replace("sc_a_", "").Split(':');
                var selectedAgent = interaction.SelectedValues.FirstOrDefault()!;
                if (selectedAgent.Equals("NextPage"))
                {
                    RespondWithAgentsList(interaction.InteractionId, data[0], data[1], int.Parse(data[2]) + 1, false);
                    return;
                }
                else if (selectedAgent.Equals("PreviousPage"))
                {
                    RespondWithAgentsList(interaction.InteractionId, data[1], data[1], int.Parse(data[2]) - 1, false);
                    return;
                }

                //data[0] = server
                //data[1] = team
                RespondWithAgentSetuped(interaction.InteractionId, user.ID, data[0], data[1], selectedAgent);
            }
        }

        private void OnModalSubmited(ModalData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("modal_nametag_"))
            {
                var data = interaction.CustomId.Replace("modal_nametag_", "").Split(':');
                var input = interaction.InputValues.FirstOrDefault().Value;


                var selectedSkin = data[7];

                //data[0] = server
                //data[1] = category
                //data[2] = team 
                //data[3] = weapon name
                //data[4] = wear
                //data[5] = seed;
                //data[6] = stattrack 
                data[7] = input;

                RespondWithSkinData(interaction.InteractionId, selectedSkin, data);
            }
            else if (interaction.CustomId.Contains("modal_seed_"))
            {
                var data = interaction.CustomId.Replace("modal_seed_", "").Split(':');
                var input = interaction.InputValues.FirstOrDefault().Value;

                if (!int.TryParse(input, out var result))
                    input = 0.ToString();

                var selectedSkin = data[5];

                //data[0] = server
                //data[1] = category
                //data[2] = team 
                //data[3] = weapon name
                //data[4] = wear
                data[5] = input;
                //data[6] = stattrack 
                //data[7] = tag 

                RespondWithSkinData(interaction.InteractionId, selectedSkin, data);
            }
            else if (interaction.CustomId.Contains("modal_wear_"))
            {
                var data = interaction.CustomId.Replace("modal_wear_", "").Split(':');
                var input = interaction.InputValues.FirstOrDefault().Value;

                if (!double.TryParse(input, CultureInfo.InvariantCulture, out var result))
                    input = 0.02.ToString();

                if (double.Parse(input, CultureInfo.InvariantCulture) < 0.02)
                    input = 0.02.ToString();
                else if (double.Parse(input, CultureInfo.InvariantCulture) > 0.8)
                    input = 0.8.ToString();

                var selectedSkin = data[4];

                //data[0] = server
                //data[1] = category
                //data[2] = team 
                //data[3] = weapon name
                data[4] = input;
                //data[5] = seed
                //data[6] = stattrack 
                //data[7] = tag 

                RespondWithSkinData(interaction.InteractionId, selectedSkin, data);
            }
        }

        public string GetSkinWear(double wear)
        {
            if (wear <= 0.07)
                return Config.WSCommand.SkinWear.FN;
            else if (wear >= 0.08 && wear <= 0.15)
                return Config.WSCommand.SkinWear.MW;
            else if (wear >= 0.16 && wear <= 0.37)
                return Config.WSCommand.SkinWear.FT;
            else if (wear >= 0.38 && wear <= 0.44)
                return Config.WSCommand.SkinWear.WW;
            else
                return Config.WSCommand.SkinWear.BS;
        }

        public string GetEmojiByRarity(string rarityColor)
        {
            switch (rarityColor)
            {
                case "#b0c3d9": //white
                    return Config.WSCommand.RarityEmojies.White;

                case "#5e98d9": // light blue
                    return Config.WSCommand.RarityEmojies.LightBlue;

                case "#4b69ff": //dark blue
                    return Config.WSCommand.RarityEmojies.Blue;

                case "#8847ff": //purple
                    return Config.WSCommand.RarityEmojies.Purple;

                case "#d32ce6": //pink
                    return Config.WSCommand.RarityEmojies.Pink;

                case "#eb4b4b": //red
                    return Config.WSCommand.RarityEmojies.Red;

                case "#e4ae39": //gold
                    return Config.WSCommand.RarityEmojies.Gold;
            }
            return "";
        }

        public async Task LoadWeaponSkins()
        {
            try
            {
                string url = "https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/skins.json";
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();

                    var deserializedJson = JsonConvert.DeserializeObject<JObject>(responseBody);
                    //var data = JsonConvert.DeserializeObject<List<AgentData>>(responseBody)!;
                    var data = deserializedJson!.ToObject<Dictionary<string, Dictionary<string, WeaponSkins>>>();
                    if (data != null)
                    {
                        SkinsList = data;
                        DiscordUtilities!.SendConsoleMessage($"A total of '{SkinsList.Count} Weapon Skins' have been loaded for SkinChanger Addon.", MessageType.Success);
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Weapon Skins is not found in the config file!", MessageType.Error);
                        throw new Exception("Weapon Skins is not found in the config file!");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while loading Weapon Skins: {ex.Message}");
            }
        }

        public async Task LoadKnifesAndGloves()
        {
            try
            {
                string url = "https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/knifesandgloves.json";
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();

                    var deserializedJson = JsonConvert.DeserializeObject<JObject>(responseBody);
                    //var data = JsonConvert.DeserializeObject<List<AgentData>>(responseBody)!;
                    var data = deserializedJson!.ToObject<Dictionary<string, KnifeAndGloveData>>();
                    if (data != null)
                    {
                        KnifesAndGloves = data;
                        DiscordUtilities!.SendConsoleMessage($"A total of '{KnifesAndGloves.Count} Knifes and Gloves' have been loaded for SkinChanger Addon.", MessageType.Success);
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Knifes and Gloves is not found in the config file!", MessageType.Error);
                        throw new Exception("Knifes and Gloves is not found in the config file!");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while loading Knifes and Gloves: {ex.Message}");
            }
        }

        public async Task LoadAgents()
        {
            try
            {
                string url = "https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/agents.json";
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();

                    var deserializedJson = JsonConvert.DeserializeObject<JObject>(responseBody);
                    //var data = JsonConvert.DeserializeObject<List<AgentData>>(responseBody)!;
                    var data = deserializedJson!.ToObject<Dictionary<string, Dictionary<string, AgentsData>>>();
                    if (data != null)
                    {
                        Agents = data;
                        DiscordUtilities!.SendConsoleMessage($"A total of '{Agents.Count} Agents' have been loaded for SkinChanger Addon.", MessageType.Success);
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Agents is not found in the config file!", MessageType.Error);
                        throw new Exception("Agents is not found in the config file!");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while loading Agents: {ex.Message}");
            }
        }

        private void LoadServersList()
        {
            storedServers.Clear();
            string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_SkinChanger_CSS/DU_SkinChanger_CSS.json";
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
                        DiscordUtilities!.SendConsoleMessage($"A total of '{storedServers.Count} servers' have been loaded for SkinChanger Addon.", MessageType.Success);
                        /*foreach (var server in storedServers)
                        {
                            var srv = server.Value;
                        }*/
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Servers List is not found in the config file!", MessageType.Error);
                        throw new Exception("Servers List is not found in the config file!");
                    }
                    return;
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Servers List configuration: '{ex.Message}'", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Servers List configuration: {ex.Message}");
                }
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
    }
}
