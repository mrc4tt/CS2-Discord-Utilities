using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static Giveaways.Giveaways;

namespace Giveaways;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Check Giveaways Server")] public bool CheckGiveaways { get; set; } = true;
    [JsonPropertyName("Log Joined Players")] public bool LogJoin { get; set; } = true;
    [JsonPropertyName("Discord Button")] public ButtonSettings ButtonSettings { get; set; } = new ButtonSettings();
    [JsonPropertyName("Giveaways List")] public GiveawaysList GiveawaysList { get; set; } = new GiveawaysList();
    [JsonPropertyName("Database Connection")] public Database Database { get; set; } = new Database();

    [JsonPropertyName("Giveaways List")]
    public Dictionary<string, string> PermissionToRole { get; set; } = new Dictionary<string, string>()
    {
        ["@discord_utilities/testflag"] = "123456789",
        ["#discord_utilities/testgroup"] = "987654321"
    };
}

public class ButtonSettings
{

}

public class GiveawaysList
{
    [JsonPropertyName("giveaway1")]
    public Dictionary<string, GiveawaysData> TEST { get; set; } = new Dictionary<string, GiveawaysData>()
    {
        {
            "giveaway1",
            new GiveawaysData
            {
                Winners = 1,
                EndDate = "2024-05-15",
                OnlyForLinkedPlayers = false,
                DiscordSettings = new DiscordSettings
                {
                    ChannelID = "123456789",
                    MessageID = "987654321",
                    JoinRequirements = new Dictionary<string, string>
                    {
                        { "Requirement1", "Value1" },
                        { "Requirement2", "Value2" }
                    },
                    WinMultiplier = new Dictionary<string, double>
                    {
                        { "Role1", 1.5 },
                        { "Role2", 2.0 }
                    },
                    EmbedFormat = new EmbedFormat
                    {
                        Content = "Giveaway Content",
                        Title = "Giveaway Title",
                        Description = "Giveaway Description",
                        Footer = "Giveaway Footer"
                    }
                },
                IngameSettings = new IngameSettings
                {
                    JoinRequirements = new Dictionary<string, string>
                    {
                        { "IngameRequirement1", "IngameValue1" },
                        { "IngameRequirement2", "IngameValue2" }
                    }
                }
            }
        }
    };
}
public class Database
{
    [JsonPropertyName("Host")] public string Host { get; set; } = "";
    [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
    [JsonPropertyName("User")] public string User { get; set; } = "";
    [JsonPropertyName("Database")] public string DatabaseName { get; set; } = "";
    [JsonPropertyName("Password")] public string Password { get; set; } = "";
}