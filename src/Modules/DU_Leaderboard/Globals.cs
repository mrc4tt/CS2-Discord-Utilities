using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Leaderboard;

public partial class Leaderboard
{
    public class ServerData
    {
        public required Dictionary<string, TopListData> TopList { get; set; }
    }

    public class TopListData
    {
        public required string Table { get; set; }
        public int TopSize { get; set; } = 15;
        public required string SteamIdColumn { get; set; }
        public required string NameColumn { get; set; }
        public List<string> StoredData { get; set; } = new();
        public Dictionary<string, List<string>> StoredDataJSON { get; set; } = new();
        public string SortedValue { get; set; } = "";
        public bool IsSortedValueJSON { get; set; }
        public AutoLeaderboardUpdate AutoLeaderboardUpdate { get; set; } = new();
        public Embed Embed { get; set; } = new();
        public DatabaseData Database { get; set; } = new();
    }

    public class AutoLeaderboardUpdate
    {
        [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = false;
        [JsonPropertyName("ChannelID")] public string ChannelID { get; set; } = "";
        [JsonPropertyName("MessageID")] public string MessageID { get; set; } = "";
    }

    /*public class StoredData
    {

        [JsonPropertyName("StoredValuesPerTable")]
        public Dictionary<string, List<string>> StoredValuesPerTable { get; set; } = new();
    }*/

    public class DatabaseData
    {
        [JsonPropertyName("Host")] public string Host { get; set; } = "";
        [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
        [JsonPropertyName("User")] public string User { get; set; } = "";
        [JsonPropertyName("Database")] public string Database { get; set; } = "";
        [JsonPropertyName("Password")] public string Password { get; set; } = "";
    }

    public class Embed
    {
        [JsonPropertyName("SilentReponse")] public bool SilentReponse { get; set; } = true;
        [JsonPropertyName("Content")] public string Content { get; set; } = "";
        [JsonPropertyName("Title")] public string Title { get; set; } = "";
        [JsonPropertyName("Description")] public string Description { get; set; } = "> Not set!";
        [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
        [JsonPropertyName("Image")] public string Image { get; set; } = "";
        [JsonPropertyName("HEXColor")] public string HEXColor { get; set; } = "#3366ff";
        [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
        [JsonPropertyName("FooterTimestamp")] public bool FooterTimestamp { get; set; } = true;
        public PlayersListFormat PlayersListFormat { get; set; } = new();
        public SearchButton SearchButton { get; set; } = new();

        internal class FieldsData
        {
            public FieldsData()
            {
            }
        }
    }

    public class PlayersListFormat
    {
        [JsonPropertyName("NameFormat")] public string NameFormat { get; set; } = "";
        [JsonPropertyName("PlaceEmotes")] public PlaceEmotes PlaceEmotes { get; set; } = new();
    }

    public class PlaceEmotes
    {
        [JsonProperty("FirstPlace")] public string FirstPlace { get; set; } = "";

        [JsonProperty("SecondPlace")] public string SecondPlace { get; set; } = "";

        [JsonProperty("ThirdPlace")] public string ThirdPlace { get; set; } = "";

        [JsonProperty("FourthPlace")] public string FourthPlace { get; set; } = "";

        [JsonProperty("FifthPlace")] public string FifthPlace { get; set; } = "";

        [JsonProperty("SixthPlace")] public string SixthPlace { get; set; } = "";

        [JsonProperty("SeventhPlace")] public string SeventhPlace { get; set; } = "";

        [JsonProperty("EighthPlace")] public string EighthPlace { get; set; } = "";

        [JsonProperty("NinthPlace")] public string NinthPlace { get; set; } = "";

        [JsonProperty("TenthPlace")] public string TenthPlace { get; set; } = "";

        [JsonProperty("EleventhPlace")] public string EleventhPlace { get; set; } = "";

        [JsonProperty("TwelfthPlace")] public string TwelfthPlace { get; set; } = "";

        [JsonProperty("ThirteenthPlace")] public string ThirteenthPlace { get; set; } = "";

        [JsonProperty("FourteenthPlace")] public string FourteenthPlace { get; set; } = "";

        [JsonProperty("FifteenthPlace")] public string FifteenthPlace { get; set; } = "";
    }

    public class SearchButton
    {
        public bool Enabled { get; set; } = false;
        public string ServerName { get; set; } = "";
        public string Text { get; set; } = "";
        public int Color { get; set; } = 3;
        public string Emoji { get; set; } = "";
    }
}

/*
    public class ServerData
    {
        public required int TopSize { get; set; } = 15;
        //public SortingData SortingData { get; set; } = new SortingData();
        //public StoredData StoredData { get; set; } = new StoredData();
        //public Embed Embed { get; set; } = new Embed();
        public required DatabaseData Database { get; set; } = new();
    }

    public class SortingData
    {
        public string Table { get; set; } = "k4ranks";
        public string SortedValue { get; set; } = "points";
        public string SteamIdColumn { get; set; } = "steam_id";
    }

    public class StoredData
    {
        public Dictionary<string, string> Tables { get; set; } = new Dictionary<string, string>
            {
                {"k4ranks", "steam_id"},
                {"k4stats", "steam_id"}
            };

        public List<string> StoredValues { get; set; } = new List<string>
            {
                "steam_id", "name", "points", "rank", "kills", "deaths"
            };
    }

    public class DatabaseData
    {
        [JsonPropertyName("Host")] public string Host { get; set; } = "";
        [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
        [JsonPropertyName("User")] public string User { get; set; } = "";
        [JsonPropertyName("Database")] public string Database { get; set; } = "";
        [JsonPropertyName("Password")] public string Password { get; set; } = "";
    }

    public class Embed
    {
        public string Content { get; set; } = "";
        public string Title { get; set; } = "🏆 {SERVER} Leaderboard (TOP 15)";
        public string Description { get; set; } = "";
        public string Thumbnail { get; set; } = "https://atrium.ai/wp-content/uploads/2021/11/How-to-Create-An-Anonymous-Leaderboard-in-Tableau-CRM-1.jpg";
        public string Image { get; set; } = "";
        public string Color { get; set; } = "#3366ff";
        public string Footer { get; set; } = "Last update";
        public bool FooterTimestamp { get; set; } = true;
        public PlayersListFormat PlayersListFormat { get; set; } = new PlayersListFormat();
        public SearchButton SearchButton { get; set; } = new SearchButton();
    }

    public class PlayersListFormat
    {
        public string NameFormat { get; set; } = "{PLACE_EMOJI} `{PLACE}.` **{name}**";
        public PlaceEmotes PlaceEmotes { get; set; } = new PlaceEmotes();
    }

    public class PlaceEmotes
    {
        public string _1 { get; set; } = ":first_place:";
        public string _2 { get; set; } = ":second_place:";
        public string _3 { get; set; } = ":third_place:";
        public string _4 { get; set; } = ":military_medal:";
        public string _5 { get; set; } = ":military_medal:";
        public string _6 { get; set; } = ":military_medal:";
        public string _7 { get; set; } = ":military_medal:";
        public string _8 { get; set; } = ":military_medal:";
        public string _9 { get; set; } = ":military_medal:";
        public string _10 { get; set; } = ":military_medal:";
        public string _11 { get; set; } = ":military_medal:";
        public string _12 { get; set; } = ":military_medal:";
        public string _13 { get; set; } = ":military_medal:";
        public string _14 { get; set; } = ":military_medal:";
        public string _15 { get; set; } = ":military_medal:";
    }

    public class SearchButton
    {
        public bool Enabled { get; set; } = false;
        public string ServerName { get; set; } = "";
        public string Text { get; set; } = "Search player stats";
        public int Color { get; set; } = 3;
        public string Emoji { get; set; } = "🔍";
    }
}*/
