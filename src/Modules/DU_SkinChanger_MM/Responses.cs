using System.Globalization;
using CounterStrikeSharp.API.Core;
using DiscordUtilitiesAPI.Builders;

namespace SkinChanger;

public partial class SkinChanger
{
    public void RespondWithNotLinked(int interactionId)
    {
        var config = Config.ResponseEmbeds.NotLinkedEmbed;
        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
        var content = Config.ResponseEmbeds.NotLinkedEmbed.Content;
        DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, true);
    }
    public void RespondWithMissingPermissions(int interactionId)
    {
        var config = Config.ResponseEmbeds.MissingPermissions;
        var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
        var content = Config.ResponseEmbeds.MissingPermissions.Content;
        DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, true);
    }

    public void RespondWithItemSetuped(int interactionId, string server, ulong userId, string userName, string itemName, string itemType, string team)
    {
        string message = "";
        string image = "";
        string defIndex = "";
        if (itemType == "knife")
        {
            var weaponName = KnifesAndGloves[itemName].WeaponName;
            defIndex = KnifesAndGloves[itemName].DefIndex;
            message = Config.MenuTranslations.KnifeUpdated;
            image = $"https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/Images/Knifes/{weaponName}.png";
        }
        else if (itemType == "glove")
        {
            var weaponName = KnifesAndGloves[itemName].WeaponName;
            defIndex = KnifesAndGloves[itemName].DefIndex;
            message = Config.MenuTranslations.GlovesUpdated;
            image = $"https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/Images/Gloves/{weaponName}.png";
        }
        else if (itemType == "agent")
        {
            defIndex = Agents[team][itemName].AgentId.Replace("agent-", "");
            message = Config.MenuTranslations.AgentUpdated;
            image = Agents[team][itemName].Image;
        }

        message = message.Replace("{KNIFE}", itemName);
        message = message.Replace("{GLOVES}", itemName);
        message = message.Replace("{AGENT}", itemName);
        string teamName = team == "CT" ? Config.MenuTranslations.TeamCT : Config.MenuTranslations.TeamT;
        message = message.Replace("{TEAM}", teamName);

        var Embed = new Embeds.Builder();
        Embed.Description = $"> {message}";
        Embed.ThumbnailUrl = image;
        Embed.Color = "#66ff66";

        var steamid = DiscordUtilities!.GetLinkedPlayers().Select(x => x).Where(x => x.Value == userId).FirstOrDefault().Key;

        _ = UpdateItems(storedServers[server], steamid.ToString(), userName, itemType, team == "CT" ? 1 : 0, defIndex);
        DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, null, Embed, null, true);
    }

    public void RespondWithSkinsSetuped(int interactionId, ulong userId, string userName, string team, string category, string weaponName, string selectedSkin, string server, string defIndex, string wear, string seed, string stattrack, string tag)
    {
        var skinInfo = SkinsList[category][weaponName].Skins[selectedSkin];
        string message = Config.MenuTranslations.SkinUpdated;

        message = message.Replace("{SKIN}", selectedSkin);
        message = message.Replace("{WEAPON}", weaponName);
        message = message.Replace("{WEAR}", wear);
        message = message.Replace("{SEED}", seed);
        string teamName = team == "CT" ? Config.MenuTranslations.TeamCT : Config.MenuTranslations.TeamT;
        message = message.Replace("{TEAM}", teamName);
        message = message.Replace("{NAMETAG}", tag);
        if (stattrack.Equals("0"))
            message = message.Replace("{STATTRAK}", Config.MenuTranslations.Disabled);
        else
            message = message.Replace("{STATTRAK}", Config.MenuTranslations.Enabled);

        var Embed = new Embeds.Builder();
        //Embed.Title = selectedSkin;
        Embed.Description = $"> {message}";
        Embed.ThumbnailUrl = skinInfo.Image;
        Embed.Color = "#66ff66";

        var steamid = DiscordUtilities!.GetLinkedPlayers().Select(x => x).Where(x => x.Value == userId).FirstOrDefault().Key;

        string skinData = $"{skinInfo.PaintIndex}:{seed}:{wear}";
        _ = UpdateSkins(storedServers[server], steamid.ToString(), userName, team == "CT" ? 1 : 0, defIndex, stattrack, skinData, tag);
        DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, Embed, null, true);
    }

    public void RespondWithSkinsList(int interactionId, string selectedWeapon, string[] data, int page)
    {
        var skinData = SkinsList[data[1]][selectedWeapon].Skins;
        var weaponName = SkinsList[data[1]][selectedWeapon].WeaponName;

        var componentsBuilder = new Components.Builder();
        var SkinsOptions = new List<Components.InteractiveMenusOptions>();

        int pageSize = 23;
        if (skinData.Count > (page + 1) * pageSize)
        {
            SkinsOptions.Add(new Components.InteractiveMenusOptions
            {
                Value = "NextPage",
                Label = Config.MenuTranslations.NextPage,
                Emoji = Config.MenuEmojies.NextPage
            });
        }

        if (page > 0)
        {
            SkinsOptions.Add(new Components.InteractiveMenusOptions
            {
                Value = "PreviousPage",
                Label = Config.MenuTranslations.PreviousPage,
                Emoji = Config.MenuEmojies.PreviousPage
            });
        }

        // Přidání skinů pro aktuální stránku
        SkinsOptions.AddRange(skinData.Skip(page * pageSize).Take(pageSize)
            .Select(skin => new Components.InteractiveMenusOptions
            {
                Value = skin.Key,
                Label = skin.Key,
                Description = Config.MenuTranslations.ClickToSelect,
                Emoji = GetEmojiByRarity(skinData[skin.Key].RarityColor)
            })
            .ToList());

        var button = new List<Components.InteractiveButtonsBuilder>()
        {
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"weaponslist_back{data[0]}:{data[1]}:{data[2]}",
                Label = Config.MenuTranslations.Back,
                Color = (Components.ButtonColor)Config.ButtonsColor.Back,
                Emoji = Config.MenuEmojies.Back
            },
        };

        var skinsMenu = new List<Components.InteractiveMenusBuilder>
        {
            new Components.InteractiveMenusBuilder
            {
                CustomId = $"sc_sk_{data[0]}:{data[1]}:{data[2]}:{selectedWeapon}:0.02:0:0:empty_tag:{page}",
                Placeholder = Config.MenuTranslations.SelectSkin,
                MinValues = 1,
                MaxValues = 1,
                Options = SkinsOptions
            }
        };

        componentsBuilder.InteractiveButtons = button;
        componentsBuilder.InteractiveMenus = skinsMenu;

        var Embed = new Embeds.Builder();
        Embed.Title = selectedWeapon;
        Embed.Description = $"> {Config.MenuTranslations.ChooseSkin}";
        Embed.ThumbnailUrl = $"https://nockycz.github.io/CS2-Discord-Utilities/API/Skins/Images/{data[1]}/{weaponName}.png";
        Embed.Color = "#ffffff";

        DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, Embed, componentsBuilder, true);
    }
    public void RespondWithSkinData(int interactionId, string selectedSkin, string[] data)
    {
        var weaponData = SkinsList[data[1]][data[3]];
        var skinInfo = SkinsList[data[1]][data[3]].Skins[selectedSkin!];

        var componentsBuilder = new Components.Builder();
        var WearOptions = new List<Components.InteractiveMenusOptions>()
                {
                    new Components.InteractiveMenusOptions
                    {
                        Value = "0.02",
                        Label = Config.WSCommand.SkinWear.FN,
                    },
                    new Components.InteractiveMenusOptions
                    {
                        Value = "0.08",
                        Label = Config.WSCommand.SkinWear.MW,
                    },
                    new Components.InteractiveMenusOptions
                    {
                        Value = "0.16",
                        Label = Config.WSCommand.SkinWear.FT,
                    },
                    new Components.InteractiveMenusOptions
                    {
                        Value = "0.38",
                        Label = Config.WSCommand.SkinWear.WW,
                    },
                    new Components.InteractiveMenusOptions
                    {
                        Value = "0.45",
                        Label = Config.WSCommand.SkinWear.BS,
                    },
                    new Components.InteractiveMenusOptions
                    {
                        Value = "Custom",
                        Label = Config.WSCommand.SkinWear.Custom,
                    }
                };

        var wearMenu = new List<Components.InteractiveMenusBuilder>
        {
            new Components.InteractiveMenusBuilder
            {
                CustomId = $"sc_sw_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{selectedSkin}:{data[5]}:{data[6]}:{data[7]}", // NASTAVEN TEAM data 2
                Placeholder = Config.MenuTranslations.SelectFloat,
                MinValues = 1,
                MaxValues = 1,
                Options = WearOptions
            }
        };

        var buttons = new List<Components.InteractiveButtonsBuilder>()
        {
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"sc_w_b_{data[0]}:{data[1]}:{data[2]}:{data[3]}", // NASTAVEN TEAM data 2
                Label = Config.MenuTranslations.Back,
                Color = (Components.ButtonColor)Config.ButtonsColor.Save,
                Emoji = Config.MenuEmojies.Back
            },
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"sc_cs{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{selectedSkin}:{data[6]}:{data[7]}", // NASTAVEN TEAM data 2
                //CustomId = $"sc_cs{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{selectedSkin}:{data[5]}:{data[6]}:{data[7]}", // NASTAVEN TEAM data 2
                Label = Config.MenuTranslations.Pattern,
                Color = (Components.ButtonColor)Config.ButtonsColor.Pattern,
                Emoji = Config.MenuEmojies.Pattern
            },
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"sc_cn_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{data[5]}:{data[6]}:{selectedSkin}", // NENASTAVENO
                Label = Config.MenuTranslations.Nametag,
                Color = (Components.ButtonColor)Config.ButtonsColor.Nametag,
                Emoji = Config.MenuEmojies.Nametag
            },
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"sc_sr_{data[0]}:{data[1]}:{data[2]}:{data[3]}:{data[4]}:{data[5]}:{data[6]}:{data[7]}:{selectedSkin}", // NENASTAVENO
                Label = Config.MenuTranslations.Stattrak,
                Color = (Components.ButtonColor)Config.ButtonsColor.Stattrak,
                Emoji = Config.MenuEmojies.Stattrak
            },
            new Components.InteractiveButtonsBuilder
            {
                CustomId = $"sc_s_{data[2]}:{data[1]}:{data[3]}:{selectedSkin}:{data[0]}:{weaponData.DefIndex}:{data[4]}:{data[5]}:{data[6]}:{data[7]}",
                Label = Config.MenuTranslations.Save,
                Color = (Components.ButtonColor)Config.ButtonsColor.Save,
                Emoji = Config.MenuEmojies.Save
            }
        };

        var stattrakValue = int.Parse(data[6]) == 0 ? Config.MenuTranslations.Disabled : Config.MenuTranslations.Enabled;
        var nametagValue = data[7].Equals("empty_tag") ? Config.MenuTranslations.NotSet : data[7];

        var Embed = new Embeds.Builder();
        Embed.Title = selectedSkin!;
        Embed.Description = $"> {Config.MenuTranslations.Wear}: `{GetSkinWear(double.Parse(data[4], CultureInfo.InvariantCulture))}` ({data[4]}) \n> {Config.MenuTranslations.Pattern}: `{data[5]}` \n> {Config.MenuTranslations.Rarity}: `{skinInfo.RarityName}`\n> {Config.MenuTranslations.Stattrak}: {stattrakValue}\n> {Config.MenuTranslations.Nametag}: `{nametagValue}`";
        Embed.Color = skinInfo.RarityColor;
        Embed.ThumbnailUrl = skinInfo.Image;

        componentsBuilder.InteractiveMenus = wearMenu;
        componentsBuilder.InteractiveButtons = buttons;
        DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, Embed, componentsBuilder, true);
    }

    public void RespondWithWeaponsList(int interactionId, string server, string category, string team, bool slashCommand)
    {
        var componentsBuilder = new Components.Builder();
        var categoryList = SkinsList
            .Where(x => x.Key == category)
            .Select(x => x.Value)
            .ToList();

        var SkinsOptions = new List<Components.InteractiveMenusOptions>();

        SkinsOptions.AddRange(categoryList
            .SelectMany(item => item.Keys)
            .Select(weapon => new Components.InteractiveMenusOptions
            {
                Value = weapon,
                Label = weapon,
                Description = Config.MenuTranslations.ClickToSelect
            })
        .ToList());

        var skinsMenu = new List<Components.InteractiveMenusBuilder>
            {
                new Components.InteractiveMenusBuilder
                {
                    CustomId = $"sc_w_{server}:{category}:{team}",
                    Placeholder = Config.MenuTranslations.SelectWeapon + $" ({category})",
                    MinValues = 1,
                    MaxValues = 1,
                    Options = SkinsOptions
                }
            };
        componentsBuilder.InteractiveMenus = skinsMenu;

        if (slashCommand)
            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content: null, null, componentsBuilder);
        else
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, null, componentsBuilder, true);
    }

    /*public void RespondWithAgentSetuped(int interactionId, ulong userId, string server, string team, string agent)
    {
        var agentData = Agents[team][agent];
        string message = Config.MenuTranslations.AgentUpdated;
        string teamName = team == "CT" ? Config.AgentsCommand.TeamCT : Config.AgentsCommand.TeamT;
        string? agentCT = null;
        string? agentT = null;
        if (team == "CT")
            agentCT = agentData.Model;
        else
            agentT = agentData.Model;

        message = message.Replace("{AGENT}", agent);
        message = message.Replace("{TEAM}", teamName);

        var Embed = new Embeds.Builder();
        Embed.Description = $"> {message}";
        Embed.ThumbnailUrl = agentData.Image;
        Embed.Color = "#66ff66";

        var steamid = DiscordUtilities!.GetLinkedPlayers().Select(x => x).Where(x => x.Value == userId).FirstOrDefault().Key;

        _ = UpdateAgent(steamid.ToString(), server, agentCT, agentT);
        DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, Embed, null, true);
    }*/

    public void RespondWithAgentsList(int interactionId, string server, string team, int page, bool slashCommand)
    {
        var componentsBuilder = new Components.Builder();
        var agentsList = Agents[team];
        var SkinsOptions = new List<Components.InteractiveMenusOptions>();
        int pageSize = 23;

        if (agentsList.Count > (page + 1) * pageSize)
        {
            SkinsOptions.Add(new Components.InteractiveMenusOptions
            {
                Value = "NextPage",
                Label = Config.MenuTranslations.NextPage,
                Emoji = Config.MenuEmojies.NextPage
            });
        }

        if (page > 0)
        {
            SkinsOptions.Add(new Components.InteractiveMenusOptions
            {
                Value = "PreviousPage",
                Label = Config.MenuTranslations.PreviousPage,
                Emoji = Config.MenuEmojies.PreviousPage
            });
        }

        SkinsOptions.AddRange(agentsList.Skip(page * pageSize).Take(pageSize)
            .Select(agent => new Components.InteractiveMenusOptions
            {
                Value = agent.Key,
                Label = agent.Key,
                Description = Config.MenuTranslations.ClickToSelect,
                Emoji = GetEmojiByRarity(agent.Value.RarityColor)
            })
            .ToList());

        var skinsMenu = new List<Components.InteractiveMenusBuilder>
        {
            new Components.InteractiveMenusBuilder
            {
                CustomId = $"sc_a_{server}:{team}:{page}",
                Placeholder = Config.MenuTranslations.SelectAgent,
                MinValues = 1,
                MaxValues = 1,
                Options = SkinsOptions
            }
        };
        componentsBuilder.InteractiveMenus = skinsMenu;

        if (slashCommand)
            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content: null, null, componentsBuilder);
        else
            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, null, null, componentsBuilder, true);
    }
}