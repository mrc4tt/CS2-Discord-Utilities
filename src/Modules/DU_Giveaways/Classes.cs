using System.Text.Json.Serialization;

namespace Giveaways
{
    public partial class Giveaways
    {
        public class EmbedFormat
        {
            [JsonPropertyName("Content")] public string Content { get; set; } = "";
            [JsonPropertyName("Title")] public string Title { get; set; } = "";
            [JsonPropertyName("Description")] public string Description { get; set; } = "";
            [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
            [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
            [JsonPropertyName("Image")] public string Image { get; set; } = "";
            [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#99ff33";
            [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
            [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
        }

        public class DiscordSettings
        {
            [JsonPropertyName("Channel ID")] public string ChannelID { get; set; } = "";
            [JsonPropertyName("Message ID")] public string MessageID { get; set; } = "";
            [JsonPropertyName("Join Requirements")] public Dictionary<string, string>? JoinRequirements { get; set; }
            [JsonPropertyName("Roles Win Chance Multiplier")] public Dictionary<string, double>? WinMultiplier { get; set; }
            [JsonPropertyName("Giveaway Embed")] public required EmbedFormat EmbedFormat { get; set; }
        }

        public class IngameAnnouncements
        {
            [JsonPropertyName("Timer")] public required int Timer { get; set; } = 180;
            [JsonPropertyName("Message")] public required string Message { get; set; }
        }

        public class IngameSettings
        {
            [JsonPropertyName("Join Requirements")] public Dictionary<string, string>? JoinRequirements { get; set; }
            [JsonPropertyName("Banner")] public string? Banner { get; set; }
            [JsonPropertyName("Giveaway Announcements")] public IngameAnnouncements? IngameAnnouncements { get; set; }
        }

        public class GiveawaysData
        {
            [JsonPropertyName("Winners")] public int Winners { get; set; } = 1;
            [JsonPropertyName("End Unix Time")] public required string EndDate { get; set; }
            [JsonPropertyName("Only For Linked Players")] public required bool OnlyForLinkedPlayers { get; set; } = false;
            [JsonPropertyName("Discord Settings")] public required DiscordSettings DiscordSettings { get; set; }
            [JsonPropertyName("Ingame Settings")] public IngameSettings? IngameSettings { get; set; }
        }
    }
}