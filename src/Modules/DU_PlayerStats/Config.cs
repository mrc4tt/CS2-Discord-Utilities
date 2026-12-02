using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static PlayerStats.PlayerStats;

namespace PlayerStats;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Discord Command Data")] public Command Command { get; set; } = new Command();

    [JsonPropertyName("Servers List")]
    public Dictionary<string, ServerData> storedServers { get; set; } = new()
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
                },
                Tables = new()
                {
                    { "zenith_player_storage", new TablesData {
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> { "steam_id", "name", "last_online" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths", "Assists", "MVP", "Headshots", "Shoots", "HitsGiven", "HitsTaken", "HeadHits", "NeckHits", "ChestHits", "LeftArmHits", "LeftLegHits", "StomachHits", "RightArmHits", "RightLegHits" } }
                            }
                        }
                    },
                    { "zenith_weapon_stats", new TablesData {
                            SteamIdColumn = "steam_id",
                            NameColumn = "",
                            StoredData = new(),
                            StoredDataJSON= new(),
                            StoredDataMultipleLines = new Dictionary<string, Dictionary<string, List<string>>>
                            {
                                { "weapon", new Dictionary<string, List<string>>
                                    {
                                        { "ak47", new List<string> { "kills", "headshots", "shots" } },
                                        { "awp", new List<string> { "kills", "headshots", "shots" } },
                                        { "deagle", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1_silencer", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1-s", new List<string> { "kills", "headshots", "shots" } }
                                    }
                                }
                            }
                        }
                    }
                },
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
                },
                Tables = new()
                {
                    { "zenith_player_storage", new TablesData {
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> { "steam_id", "name", "last_online" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths", "Assists", "MVP", "Headshots", "Shoots", "HitsGiven", "HitsTaken", "HeadHits", "NeckHits", "ChestHits", "LeftArmHits", "LeftLegHits", "StomachHits", "RightArmHits", "RightLegHits" } }
                            }
                        }
                    },
                    { "zenith_weapon_stats", new TablesData {
                            SteamIdColumn = "steam_id",
                            NameColumn = "",
                            StoredData = new (),
                            StoredDataJSON= new(),
                            StoredDataMultipleLines = new Dictionary<string, Dictionary<string, List<string>>>
                            {
                                { "weapon", new Dictionary<string, List<string>>
                                    {
                                        { "ak47", new List<string> { "kills", "headshots", "shots" } },
                                        { "awp", new List<string> { "kills", "headshots", "shots" } },
                                        { "deagle", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1_silencer", new List<string> { "kills", "headshots", "shots" } },
                                        { "m4a1-s", new List<string> { "kills", "headshots", "shots" } }
                                    }
                                }
                            }
                        }
                    }
                },
            }
        }
    };
    [JsonPropertyName("Response Embeds")] public Embeds Embeds { get; set; } = new();
    [JsonPropertyName("Search Player Modal")] public SearchPlayerModal SearchPlayerModal { get; set; } = new();
}

public class Command
{
    [JsonPropertyName("Command Name")] public string CommandName { get; set; } = "stats";
    [JsonPropertyName("Command Description")] public string CommandDescription { get; set; } = "Display player statistics";
    [JsonPropertyName("Server Option Name")] public string ServerOptionName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerOptionDescription { get; set; } = "Which server to take statistics from";

    [JsonPropertyName("Search By Name Option")] public SearchCommandNameOption SearchCommandNameOption { get; set; } = new();
    [JsonPropertyName("Search By SteamID Option")] public SearchCommandSteamdIdOption SearchCommandSteamdIdOption { get; set; } = new();
    [JsonPropertyName("Search By Discord User Option")] public SearchCommandDiscordUserOption SearchCommandDiscordUserOption { get; set; } = new();
    //[JsonPropertyName("Value Option Name")] public string ValueOptionName { get; set; } = "name";
    //[JsonPropertyName("Value Option Description")] public string ValueOptionDescription { get; set; } = "Name of player";
}

public class SearchCommandNameOption
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("PlayerName Option Name")] public string Name { get; set; } = "name";
    [JsonPropertyName("PlayerName Option Description")] public string Description { get; set; } = "Player's name";
}

public class SearchCommandSteamdIdOption
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("PlayerSteamID Option Name")] public string Name { get; set; } = "steamid";
    [JsonPropertyName("PlayerSteamID Option Description")] public string Description { get; set; } = "Player's SteamID";
}

public class SearchCommandDiscordUserOption
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("DiscordUser Option Name")] public string Name { get; set; } = "user";
    [JsonPropertyName("DiscordUser Option Description")] public string Description { get; set; } = "Player's Discord Name";
}

public class Embeds
{
    [JsonPropertyName("Stats Found")] public StatsFound StatsFound { get; set; } = new StatsFound();
    [JsonPropertyName("Multiple Matches Found")] public MultipleMatches MultipleMatches { get; set; } = new MultipleMatches();
    [JsonPropertyName("Stats Not Found")] public StatsNotFound StatsNotFound { get; set; } = new StatsNotFound();
    [JsonPropertyName("Invalid Search Format")] public InvalidSearchFormat InvalidSearchFormat { get; set; } = new InvalidSearchFormat();
    [JsonPropertyName("Player Is Not Linked")] public PlayerIsNotLinked PlayerIsNotLinked { get; set; } = new();
    [JsonPropertyName("Invalid Format")] public InvalidFormat InvalidFormat { get; set; } = new();
}

public class InvalidFormat
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Invalid Format! You must complete one of the options!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff6666";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class PlayerIsNotLinked
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> User <@{DiscordUser.ID}> does not have an account linked to steam!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff6666";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class StatsFound
{
    //"Kills", "Deaths", "Assists", "MVP", "Headshots", "Shoots", "HitsGiven", "HitsTaken", "HeadHits", "NeckHits", 
    //"ChestHits", "LeftArmHits", "LeftLegHits", "StomachHits", "RightArmHits", "RightLegHits"
    [JsonPropertyName("Silent Response")] public bool SilentResponse { get; set; } = true;
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "Statistics of player {name}";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> 🎖️ Rank: `{JSON_Rank}` (`{JSON_Points}` Points)\n> 📅 Last connection: `{last_online}`\n\n ";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "> 🎮 Game Stats;-# Total Kills: `{JSON_Kills}`\n-# Total Deaths: `{JSON_Deaths}`\n-# Total Headshots: `{JSON_Headshots}`\n-# Total Assists: `{JSON_Assists}`\n-# Total Shoots: `{JSON_Shoots}`;true|> 🔫 Weapon Stats;**AK47** - `{ak47_kills}` Kills (`{ak47_headshots}` HS)\n**M4A4** -`{m4a1_kills}` Kills (`{m4a1_headshots}` HS)\n**M4A1-S** -`{m4a1_silencer_kills}` Kills (`{m4a1_silencer_headshots}` HS)\n**AWP** -`{awp_kills}` Kills (`{awp_headshots}` HS)\n**Deagle** -`{deagle_kills}` Kills (`{deagle_headshots}` HS);true|> 🎯 Hits (Given: {JSON_HitsGiven} / Taken: {JSON_HitsTaken});-# Head: `{JSON_HeadHits}`\n-# Neck: `{JSON_NeckHits}`\n-# Chest: `{JSON_ChestHits}`\n-# Stomach: `{JSON_StomachHits}`\n-# Left Arm: `{JSON_LeftArmHits}`\n-# Right Arm: `{JSON_RightArmHits}`\n-# Left Leg: `{JSON_LeftLegHits}`\n-# Right Leg: `{JSON_RightLegHits}`;false";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#00ccff";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class StatsNotFound
{
    [JsonPropertyName("Silent Response")] public bool SilentResponse { get; set; } = true;
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> No results were found for the specified value `{VALUE}`!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff8000";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class InvalidSearchFormat
{
    [JsonPropertyName("Silent Response")] public bool SilentResponse { get; set; } = true;
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> The entered value `{VALUE}` is not in a valid format!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff3333";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class MultipleMatches
{
    [JsonPropertyName("Silent Response")] public bool SilentResponse { get; set; } = true;
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> More results were found for `{VALUE}` value on server `{SERVER}`!\n\n> ⬇️ Select a player from the list below ⬇️";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff5050";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Stats Found")] public MultipleMatchesMenu MultipleMatchesMenu { get; set; } = new MultipleMatchesMenu();
}

public class MultipleMatchesMenu
{
    [JsonPropertyName("Select Menu Name")] public string MenuName { get; set; } = "Select a player";
    [JsonPropertyName("Select Menu Format")] public string PlayersMenuFormat { get; set; } = "{name}";
    [JsonPropertyName("Select Menu Description Format")] public string PlayersMenuDescriptionFormat { get; set; } = "{steam_id}";
    [JsonPropertyName("Select Menu Emoji")] public string PlayersMenuEmoji { get; set; } = "";
}

public class SearchPlayerModal
{
    [JsonPropertyName("Modal Name")] public string Name { get; set; } = "Search Player Stats";
    [JsonPropertyName("Value Label")] public string Label { get; set; } = "Insert player name";
    [JsonPropertyName("Value Min Length")] public int MinLength { get; set; } = 3;
    [JsonPropertyName("Value Max Length")] public int MaxLength { get; set; } = 32;
}
