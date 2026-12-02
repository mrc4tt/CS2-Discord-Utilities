using System.Text.Json.Serialization;

namespace Store;

public partial class Store
{
    public Dictionary<ulong, OrderData> OrdersList = new();
    public Dictionary<string, MessageData> LoadedMessage = new();

    public class OrderData
    {
        public required string MessageID { get; set; }
        public required string ProductName { get; set; }
        public required string InvoiceID { get; set; }
        public required string DiscordUserName { get; set; }
        public required string DiscordUserID { get; set; }
        public required ulong SteamId { get; set; }
        public required DateTime CreatedTime { get; set; }
    }

    public class MessageData
    {
        //public string LogChannelID { get; set; } = "";
        public Embed Embed { get; set; } = new();
        public List<ProductData> Products { get; set; } = new();
    }
    public class ProductData
    {
        [JsonPropertyName("Name")] public string Name { get; set; } = "";
        [JsonPropertyName("Price")] public double Price { get; set; } = 0.00;
        [JsonPropertyName("CommandsAfterPurcharse")] public List<KeyValuePair<string, string>> CommandsAfterPurcharse { get; set; } = new();
        [JsonPropertyName("RolesAfterPurcharse")] public List<string> RolesAfterPurcharse { get; set; } = new();
        [JsonPropertyName("SQLCommandAfterPurcharse")] public string SQLCommandAfterPurcharse { get; set; } = "";
        [JsonPropertyName("Button")] public Button Button { get; set; } = new();
    }

    public class Embed
    {
        [JsonPropertyName("Content")] public string Content { get; set; } = "";
        [JsonPropertyName("Title")] public string Title { get; set; } = "";
        [JsonPropertyName("Description")] public string Description { get; set; } = "> Not set!";
        [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
        [JsonPropertyName("Image")] public string Image { get; set; } = "";
        [JsonPropertyName("HEXColor")] public string HEXColor { get; set; } = "#3366ff";
        [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
        [JsonPropertyName("FooterTimestamp")] public bool FooterTimestamp { get; set; } = true;
    }

    public class Button
    {
        [JsonPropertyName("Text")] public string Text { get; set; } = "";
        [JsonPropertyName("Color")] public int Color { get; set; } = 1;
        [JsonPropertyName("Emoji")] public string Emoji { get; set; } = "";
    }
}