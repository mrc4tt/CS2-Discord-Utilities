using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static Leaderboard.Leaderboard;

namespace Leaderboard;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Discord Command Data")] public Command CommandData { get; set; } = new();
    [JsonPropertyName("Servers List")]
    public Dictionary<string, ServerData> storedServers { get; set; } = new()
    {
        {
            "Public", new ServerData{
                TopList = new()
                {
                    { "TOP Players by Points", new TopListData {
                            Table = "zenith_player_storage",
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> () { "name", "steam_id" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths" } }
                            },
                            TopSize = 10,
                            SortedValue = "Points",
                            IsSortedValueJSON = true,
                            AutoLeaderboardUpdate = new AutoLeaderboardUpdate()
                            {
                                Enabled = false,
                                ChannelID = "",
                                MessageID = ""
                            },
                            Embed = new Embed()
                            {
                                SilentReponse = true,
                                Content = "",
                                Title = "🏆 Leaderboard • Most Points (Public)",
                                Description = "> This is the leaderboard for the public server.",
                                Thumbnail = "",
                                Image = "",
                                HEXColor = "#99cc00",
                                Footer = "Last update",
                                FooterTimestamp = true,
                                PlayersListFormat = new PlayersListFormat()
                                {
                                    NameFormat = "{PLACE_EMOJI} `{PLACE}.` **[{name}](https://steamcommunity.com/profiles/{steam_id})** (Points: {JSON_Points})\nKills: {JSON_Kills} | Deaths: {JSON_Deaths}\n",
                                    PlaceEmotes = new PlaceEmotes()
                                    {
                                        FirstPlace = ":first_place:",
                                        SecondPlace = ":second_place:",
                                        ThirdPlace = ":third_place:",
                                        FourthPlace = ":military_medal:",
                                        FifthPlace = ":military_medal:",
                                        SixthPlace = ":military_medal:",
                                        SeventhPlace = ":military_medal:",
                                        EighthPlace = ":military_medal:",
                                        NinthPlace = ":military_medal:",
                                        TenthPlace = ":military_medal:",
                                        EleventhPlace = ":military_medal:",
                                        TwelfthPlace = ":military_medal:",
                                        ThirteenthPlace = ":military_medal:",
                                        FourteenthPlace = ":military_medal:",
                                        FifteenthPlace = ":military_medal:"
                                    }
                                },
                                SearchButton = new SearchButton()
                                {
                                    Enabled = false,
                                    ServerName = "Public",
                                    Text = "Search Player Stats (Public)",
                                    Color = 3,
                                    Emoji = ":mag:"
                                }
                            },
                            Database = new DatabaseData()
                            {
                                Host = "",
                                Port = 3306,
                                User = "",
                                Database = "",
                                Password = ""
                            }
                        }
                    },
                    { "TOP Players by Kills", new TopListData {
                            Table = "zenith_player_storage",
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> () { "name", "steam_id" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths" } }
                            },
                            TopSize = 10,
                            SortedValue = "Kills",
                            IsSortedValueJSON = true,
                            AutoLeaderboardUpdate = new AutoLeaderboardUpdate()
                            {
                                Enabled = false,
                                ChannelID = "",
                                MessageID = ""
                            },
                            Embed = new Embed()
                            {
                                SilentReponse = true,
                                Content = "",
                                Title = "🏆 Leaderboard • Most Kills (Public)",
                                Description = "This is the leaderboard for the public server.",
                                Thumbnail = "",
                                Image = "",
                                HEXColor = "#3399ff",
                                Footer = "Last update",
                                FooterTimestamp = true,
                                PlayersListFormat = new PlayersListFormat()
                                {
                                    NameFormat = "{PLACE_EMOJI} `{PLACE}.` **[{name}](https://steamcommunity.com/profiles/{steam_id})** (Kills: {JSON_Kills}) | Deaths: {JSON_Deaths}\n",
                                    PlaceEmotes = new PlaceEmotes()
                                    {
                                        FirstPlace = ":first_place:",
                                        SecondPlace = ":second_place:",
                                        ThirdPlace = ":third_place:",
                                        FourthPlace = ":military_medal:",
                                        FifthPlace = ":military_medal:",
                                        SixthPlace = ":military_medal:",
                                        SeventhPlace = ":military_medal:",
                                        EighthPlace = ":military_medal:",
                                        NinthPlace = ":military_medal:",
                                        TenthPlace = ":military_medal:",
                                        EleventhPlace = ":military_medal:",
                                        TwelfthPlace = ":military_medal:",
                                        ThirteenthPlace = ":military_medal:",
                                        FourteenthPlace = ":military_medal:",
                                        FifteenthPlace = ":military_medal:"
                                    }
                                },
                                SearchButton = new SearchButton()
                                {
                                    Enabled = false,
                                    ServerName = "Public",
                                    Text = "Search Player Stats (Public)",
                                    Color = 3,
                                    Emoji = ":mag:"
                                }
                            },
                            Database = new DatabaseData()
                            {
                                Host = "",
                                Port = 3306,
                                User = "",
                                Database = "",
                                Password = ""
                            }
                        }
                    }
                }
            }
        },
        {
            "Only Mirage", new ServerData{
                TopList = new()
                {
                    { "TOP Players by Points", new TopListData {
                            Table = "zenith_player_storage",
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> () { "name", "steam_id" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths" } }
                            },
                            TopSize = 10,
                            SortedValue = "Points",
                            IsSortedValueJSON = true,
                            AutoLeaderboardUpdate = new AutoLeaderboardUpdate()
                            {
                                Enabled = false,
                                ChannelID = "",
                                MessageID = ""
                            },
                            Embed = new Embed()
                            {
                                SilentReponse = true,
                                Content = "",
                                Title = "🏆 Leaderboard • Most Points (Only Mirage)",
                                Description = "This is the leaderboard for the Only Mirage server.",
                                Thumbnail = "",
                                Image = "",
                                HEXColor = "#3399ff",
                                Footer = "Last update",
                                FooterTimestamp = true,
                                PlayersListFormat = new PlayersListFormat()
                                {
                                    NameFormat = "{PLACE_EMOJI} `{PLACE}.` **[{name}](https://steamcommunity.com/profiles/{steam_id})** (Points: {JSON_Points})\nKills: {JSON_Kills} | Deaths: {JSON_Deaths}\n",
                                    PlaceEmotes = new PlaceEmotes()
                                    {
                                        FirstPlace = ":first_place:",
                                        SecondPlace = ":second_place:",
                                        ThirdPlace = ":third_place:",
                                        FourthPlace = ":military_medal:",
                                        FifthPlace = ":military_medal:",
                                        SixthPlace = ":military_medal:",
                                        SeventhPlace = ":military_medal:",
                                        EighthPlace = ":military_medal:",
                                        NinthPlace = ":military_medal:",
                                        TenthPlace = ":military_medal:",
                                        EleventhPlace = ":military_medal:",
                                        TwelfthPlace = ":military_medal:",
                                        ThirteenthPlace = ":military_medal:",
                                        FourteenthPlace = ":military_medal:",
                                        FifteenthPlace = ":military_medal:"
                                    }
                                },
                                SearchButton = new SearchButton()
                                {
                                    Enabled = false,
                                    ServerName = "Only Mirage",
                                    Text = "Search Player Stats (Only Mirage)",
                                    Color = 3,
                                    Emoji = ":mag:"
                                }
                            },
                            Database = new DatabaseData()
                            {
                                Host = "",
                                Port = 3306,
                                User = "",
                                Database = "",
                                Password = ""
                            }
                        }
                    },
                    { "TOP Players by Kills", new TopListData {
                            Table = "zenith_player_storage",
                            SteamIdColumn = "steam_id",
                            NameColumn = "name",
                            StoredData = new List<string> () { "name", "steam_id" },
                            StoredDataJSON = new Dictionary<string, List<string>>
                            {
                                { "K4-Zenith-Ranks.storage", new List<string> { "Rank", "Points" } },
                                { "K4-Zenith-Stats.storage", new List<string> { "Kills", "Deaths" } }
                            },
                            TopSize = 10,
                            SortedValue = "Kills",
                            IsSortedValueJSON = true,
                            AutoLeaderboardUpdate = new AutoLeaderboardUpdate()
                            {
                                Enabled = false,
                                ChannelID = "",
                                MessageID = ""
                            },
                            Embed = new Embed()
                            {
                                SilentReponse = true,
                                Content = "",
                                Title = "🏆 Leaderboard • Most Kills (Only Mirage)",
                                Description = "This is the leaderboard for the Only Mirage server.",
                                Thumbnail = "",
                                Image = "",
                                HEXColor = "#3399ff",
                                Footer = "Last update",
                                FooterTimestamp = true,
                                PlayersListFormat = new PlayersListFormat()
                                {
                                    NameFormat = "{PLACE_EMOJI} `{PLACE}.` **[{name}](https://steamcommunity.com/profiles/{steam_id})** (Kills: {JSON_Kills}) | Deaths: {JSON_Deaths}\n",
                                    PlaceEmotes = new PlaceEmotes()
                                    {
                                        FirstPlace = ":first_place:",
                                        SecondPlace = ":second_place:",
                                        ThirdPlace = ":third_place:",
                                        FourthPlace = ":military_medal:",
                                        FifthPlace = ":military_medal:",
                                        SixthPlace = ":military_medal:",
                                        SeventhPlace = ":military_medal:",
                                        EighthPlace = ":military_medal:",
                                        NinthPlace = ":military_medal:",
                                        TenthPlace = ":military_medal:",
                                        EleventhPlace = ":military_medal:",
                                        TwelfthPlace = ":military_medal:",
                                        ThirteenthPlace = ":military_medal:",
                                        FourteenthPlace = ":military_medal:",
                                        FifteenthPlace = ":military_medal:"
                                    }
                                },
                                SearchButton = new SearchButton()
                                {
                                    Enabled = false,
                                    ServerName = "Only Mirage",
                                    Text = "Search Player Stats (Only Mirage)",
                                    Color = 3,
                                    Emoji = ":mag:"
                                }
                            },
                            Database = new DatabaseData()
                            {
                                Host = "",
                                Port = 3306,
                                User = "",
                                Database = "",
                                Password = ""
                            }
                        }
                    }
                }
            }
        }
    };
}

public class Command
{
    [JsonPropertyName("Allow Command")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Command Name")] public string CommandName { get; set; } = "leaderboard";
    [JsonPropertyName("Command Description")] public string CommandDescription { get; set; } = "View server leaderboard";
    [JsonPropertyName("Server Option Name")] public string ServerOptionName { get; set; } = "server";
    [JsonPropertyName("Server Option Description")] public string ServerOptionDescription { get; set; } = "Which server to take leaderboard from";
    [JsonPropertyName("Top List Option Name")] public string TopListOptionName { get; set; } = "leaderboard";
    [JsonPropertyName("Top List Option Description")] public string TopListOptionDescription { get; set; } = "Which type of leadboard do you want to get?";
}