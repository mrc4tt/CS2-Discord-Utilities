using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static SkinChanger.SkinChanger;

namespace SkinChanger;

public class Config : BasePluginConfig
{
    [JsonPropertyName("API Base Url")] public string ApiBaseUrl { get; set; } = "https://cs2du.miksen.me";
    [JsonPropertyName("Servers List")]
    public Dictionary<string, ServerData> StoredServers { get; set; } = new()
    {
        {
            "Public", new ServerData
            {
                Database = new DatabaseData
                {
                    Host = "",
                    Port = 3306,
                    User = "",
                    Database = "",
                    Password = ""
                }
            }
        },
        {
            "Only Mirage", new ServerData
            {
                Database = new DatabaseData
                {
                    Host = "",
                    Port = 3306,
                    User = "",
                    Database = "",
                    Password = ""
                }
            }
        }
    };

    [JsonPropertyName("Menu Emotes")] public MenuEmojies MenuEmojies { get; set; } = new();
    [JsonPropertyName("Menu Translations")] public MenuTranslations MenuTranslations { get; set; } = new();
    [JsonPropertyName("Weapon Skins Command")] public WSCommand WSCommand { get; set; } = new();
    [JsonPropertyName("Knifes Command")] public KnifesCommand KnifesCommand { get; set; } = new();
    [JsonPropertyName("Gloves Command")] public GlovesCommand GlovesCommand { get; set; } = new();
    [JsonPropertyName("Agents Command")] public AgentsCommand AgentsCommand { get; set; } = new();
    [JsonPropertyName("Buttons Color")] public ButtonsColor ButtonsColor { get; set; } = new();
    [JsonPropertyName("Response Embeds")] public ResponseEmbeds ResponseEmbeds { get; set; } = new();
}

public class WSCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Role")] public string RequiredRole { get; set; } = "";
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "skins";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "Set up your Weapon Skins";
    [JsonPropertyName("Server Option Name")] public string ServerName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerDescription { get; set; } = "Select a server";
    [JsonPropertyName("Team Option Name")] public string TeamName { get; set; } = "team";
    [JsonPropertyName("Team Option Description")] public string TeamDescription { get; set; } = "Select a team";
    [JsonPropertyName("Category Option Name")] public string CategoryName { get; set; } = "category";
    [JsonPropertyName("Category Option Description")] public string CategoryDescription { get; set; } = "Select a weapon category";
    [JsonPropertyName("Categories Names")] public Categories Categories { get; set; } = new();
    [JsonPropertyName("Skin Wear Names")] public SkinWear SkinWear { get; set; } = new();
    [JsonPropertyName("Rarity Emotes")] public RarityEmojies RarityEmojies { get; set; } = new();
}

public class KnifesCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Role")] public string RequiredRole { get; set; } = "";
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "knifes";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "Set up your Knife";
    [JsonPropertyName("Server Option Name")] public string ServerName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerDescription { get; set; } = "Select a server";
    [JsonPropertyName("Team Option Name")] public string TeamName { get; set; } = "team";
    [JsonPropertyName("Team Option Description")] public string TeamDescription { get; set; } = "Select a team";
    [JsonPropertyName("Knife Option Name")] public string KnifeName { get; set; } = "weapon";
    [JsonPropertyName("Knife Option Description")] public string KnifeDescription { get; set; } = "Select a knife";
}

public class GlovesCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Role")] public string RequiredRole { get; set; } = "";
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "gloves";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "Set up your Gloves";
    [JsonPropertyName("Server Option Name")] public string ServerName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerDescription { get; set; } = "Select a server";
    [JsonPropertyName("Team Option Name")] public string TeamName { get; set; } = "team";
    [JsonPropertyName("Team Option Description")] public string TeamDescription { get; set; } = "Select a team";
    [JsonPropertyName("Gloves Option Name")] public string GlovesName { get; set; } = "weapon";
    [JsonPropertyName("Gloves Option Description")] public string GlovesDescription { get; set; } = "Select a gloves";
}

public class AgentsCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Role")] public string RequiredRole { get; set; } = "";
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "agents";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "Set up your Agents";
    [JsonPropertyName("Server Option Name")] public string ServerName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerDescription { get; set; } = "Select a server";
    [JsonPropertyName("Team Option Name")] public string TeamName { get; set; } = "team";
    [JsonPropertyName("Team Option Description")] public string TeamDescription { get; set; } = "Select a team";
    [JsonPropertyName("Team CT")] public string TeamCT { get; set; } = "Counter-Terrorist";
    [JsonPropertyName("Team T")] public string TeamT { get; set; } = "Terrorist";
}


public class Categories
{
    [JsonPropertyName("Rifles")] public string Rifles { get; set; } = "Rifles";
    [JsonPropertyName("Pistols")] public string Pistols { get; set; } = "Pistols";
    [JsonPropertyName("Heavy")] public string Heavy { get; set; } = "Heavy";
    [JsonPropertyName("SMG")] public string SMG { get; set; } = "SMG";
    [JsonPropertyName("Knifes")] public string Knifes { get; set; } = "Knifes";
    [JsonPropertyName("Gloves")] public string Gloves { get; set; } = "Gloves";
}

public class SkinWear
{
    [JsonPropertyName("Factory New")] public string FN { get; set; } = "Factory New";
    [JsonPropertyName("Minimal Wear")] public string MW { get; set; } = "Minimal Wear";
    [JsonPropertyName("Field Tested")] public string FT { get; set; } = "Field-Tested";
    [JsonPropertyName("Well Worn")] public string WW { get; set; } = "Well-Worn";
    [JsonPropertyName("Battle Scarred")] public string BS { get; set; } = "Battle-Scarred";
    [JsonPropertyName("Custom")] public string Custom { get; set; } = "Custom Float";
}

public class RarityEmojies
{
    [JsonPropertyName("Consumer Grade")] public string White { get; set; } = ":white_circle:";
    [JsonPropertyName("Industrial Grade")] public string LightBlue { get; set; } = ":blue_circle:";
    [JsonPropertyName("Mil-Spec")] public string Blue { get; set; } = ":blue_circle:";
    [JsonPropertyName("Restricted")] public string Purple { get; set; } = ":purple_circle:";
    [JsonPropertyName("Classified")] public string Pink { get; set; } = ":purple_circle:";
    [JsonPropertyName("Covert & Extraordinary")] public string Red { get; set; } = ":red_circle:";
    [JsonPropertyName("Contraband ")] public string Gold { get; set; } = ":orange_circle:";
}

public class MenuTranslations
{
    [JsonPropertyName("SelectWeapon")] public string SelectWeapon { get; set; } = "Select a weapon";
    [JsonPropertyName("SelectSkin")] public string SelectSkin { get; set; } = "Select a skin";
    [JsonPropertyName("SelectAgent")] public string SelectAgent { get; set; } = "Select a agent";
    [JsonPropertyName("ChooseSkin")] public string ChooseSkin { get; set; } = "Please choose a skin";
    [JsonPropertyName("SelectFloat")] public string SelectFloat { get; set; } = "Select a skin wear";
    [JsonPropertyName("ClickToSelect")] public string ClickToSelect { get; set; } = "Click to select";
    [JsonPropertyName("NextPage")] public string NextPage { get; set; } = "Next Page";
    [JsonPropertyName("PreviousPage")] public string PreviousPage { get; set; } = "Previous Page";
    [JsonPropertyName("Back")] public string Back { get; set; } = "Back";
    [JsonPropertyName("Pattern")] public string Pattern { get; set; } = "Seed / Pattern";
    [JsonPropertyName("Wear")] public string Wear { get; set; } = "Wear";
    [JsonPropertyName("Rarity")] public string Rarity { get; set; } = "Rarity";
    [JsonPropertyName("Save")] public string Save { get; set; } = "Save";
    [JsonPropertyName("ChangeSkinWear")] public string ChangeSkinWear { get; set; } = "Change a skin wear";
    [JsonPropertyName("Float")] public string Float { get; set; } = "Float";
    [JsonPropertyName("ChangePattern")] public string ChangePattern { get; set; } = "Change a seed / pattern";
    [JsonPropertyName("SkinUpdated")] public string SkinUpdated { get; set; } = "Your skin for the weapon **{WEAPON}** (Team: {TEAM}) has been successfully set to `{SKIN}`\n\n> Wear: `{WEAR}`\n> Pattern / Seed: `{SEED}`\n> Nametag: `{NAMETAG}`\n> Stattrak: {STATTRAK}\n\n- To update your skins, type **/wp** in the game";
    [JsonPropertyName("KnifeUpdated")] public string KnifeUpdated { get; set; } = "Your knife for team **{TEAM}** has been successfully set to `{KNIFE}`. To update your skins, type **/wp** in the game";
    [JsonPropertyName("GlovesUpdated")] public string GlovesUpdated { get; set; } = "Your gloves for team **{TEAM}** has been successfully set to `{GLOVES}`. To update your skins, type **/wp** in the game";
    [JsonPropertyName("AgentUpdated")] public string AgentUpdated { get; set; } = "Your agent for team **{TEAM}** has been successfully set to `{AGENT}`. To update your skins, type **/wp** in the game";
    [JsonPropertyName("Team CT")] public string TeamCT { get; set; } = "Counter-Terrorist";
    [JsonPropertyName("Team T")] public string TeamT { get; set; } = "Terrorist";
    [JsonPropertyName("Stattrak")] public string Stattrak { get; set; } = "Stattrak";
    [JsonPropertyName("Enabled")] public string Enabled { get; set; } = "ON :green_circle:";
    [JsonPropertyName("Disabled")] public string Disabled { get; set; } = "OFF :red_circle:";
    [JsonPropertyName("Nametag")] public string Nametag { get; set; } = "Nametag";
    [JsonPropertyName("Notset")] public string NotSet { get; set; } = "Not Set";
}

public class MenuEmojies
{
    [JsonPropertyName("Previous Page")] public string PreviousPage { get; set; } = ":arrow_left:";
    [JsonPropertyName("Next Page")] public string NextPage { get; set; } = ":arrow_right:";
    [JsonPropertyName("Back")] public string Back { get; set; } = ":back:";
    [JsonPropertyName("Pattern")] public string Pattern { get; set; } = ":pencil:";
    [JsonPropertyName("Nametag")] public string Nametag { get; set; } = ":card_index:";
    [JsonPropertyName("Stattrak")] public string Stattrak { get; set; } = ":bar_chart:";
    [JsonPropertyName("Save")] public string Save { get; set; } = ":pushpin:";
}

public class ButtonsColor
{
    [JsonPropertyName("Back")] public int Back { get; set; } = 4;
    [JsonPropertyName("Pattern")] public int Pattern { get; set; } = 1;
    [JsonPropertyName("Nametag")] public int Nametag { get; set; } = 1;
    [JsonPropertyName("Stattrak")] public int Stattrak { get; set; } = 1;
    [JsonPropertyName("Save")] public int Save { get; set; } = 3;
}

public class ResponseEmbeds
{
    [JsonPropertyName("Not Linked")] public NotLinkedEmbed NotLinkedEmbed { get; set; } = new();
    [JsonPropertyName("Missing Permissions")] public MissingPermissions MissingPermissions { get; set; } = new();
}

public class NotLinkedEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> You can't set up skins and weapons because you don't have your Discord account linked to your Steam profile!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class MissingPermissions
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> You do not have permissions for this command!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}