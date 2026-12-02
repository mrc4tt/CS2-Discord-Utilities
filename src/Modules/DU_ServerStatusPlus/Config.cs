using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static ServerStatus.ServerStatus;

namespace ServerStatus;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Server Status Method")] public int MethodType { get; set; } = 1;
    [JsonPropertyName("Multiple Method (1)")] public MultipleMethod MultipleMethod { get; set; } = new();
    [JsonPropertyName("Single Method (2)")] public SingleMethod SingleMethod { get; set; } = new();
}

public class MultipleMethod
{
    [JsonPropertyName("Type Method")] public int ServerMethod { get; set; } = 0;
    [JsonPropertyName("Response Server")] public ResponseServer ResponseServer { get; set; } = new();
}

public class ResponseServer
{
    [JsonPropertyName("Channel ID")] public string ChannelID { get; set; } = "";
    [JsonPropertyName("Message ID")] public string MessageID { get; set; } = "";
    [JsonPropertyName("Server List")]
    public Dictionary<string, ServerData> ServerList { get; set; } = new()
    {
        {
            "0.0.0.0:00000",
                new ServerData
                {
                    Number = "Server1",
                    Name = "Only Mirage",
                    Emoji = ":gun:"
                }
        },
        {
            "1.1.1.1:11111",
                new ServerData
                {
                    Number = "Server2",
                    Name = "Retakes",
                    Emoji = ":stopwatch:"
                }
        }
    };
    [JsonPropertyName("Multiple Server Status Embed")] public MultipleEmbedFormat MultipleEmbedFormat { get; set; } = new();
}

public class ServerData
{
    [JsonPropertyName("Server Number")] public string Number { get; set; } = "";
    [JsonPropertyName("Server Name")] public string Name { get; set; } = "";
    [JsonPropertyName("Server Emoji")] public string Emoji { get; set; } = "";
};

public class MultipleEmbedFormat
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "Our Servers";
    [JsonPropertyName("Description")] public string Description { get; set; } = "";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "Only Mirage;> **IP:** [`{Server1.IP}`]({Server1.JoinUrl})\n> **Map:** `{Server1.MapName}`\n> **Players:** `{Server1.OnlinePlayers}`/`{Server1.MaxPlayers}`;false|Retakes;> **IP:** [`{Server2.IP}`]({Server2.JoinUrl})\n> **Map:** `{Server2.MapName}`\n> **Players:** `{Server2.OnlinePlayers}`/`{Server2.MaxPlayers}`;false";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff3333";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "Join Us!";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = true;
    [JsonPropertyName("Custom Link Buttons")]
    public List<CustomButtonData> CustomLinkButtons { get; set; } = new()
    {
        new CustomButtonData
        {
            Text = "Our Website",
            URL = "https://example.com",
            Emoji = ":globe_with_meridians:"
        }
    };
    [JsonPropertyName("Menu Translations")] public MenuTranslations MenuTranslations { get; set; } = new();
}

public class MenuTranslations
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "Select a server";
    [JsonPropertyName("Name")] public string Name { get; set; } = "{Server.Name}";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Click for more information";
}

public class SingleMethod
{
    [JsonPropertyName("Update Time")] public int UpdateTimer { get; set; } = 0;
    [JsonPropertyName("Channel ID")] public string ChannelID { get; set; } = "";
    [JsonPropertyName("Message ID")] public string MessageID { get; set; } = "";
    [JsonPropertyName("Admin Roles ID")] public string RoleId { get; set; } = "";
    [JsonPropertyName("Server Status Embed")] public ServerStatusEmbed ServerStatusEmbed { get; set; } = new ServerStatusEmbed();
}

public class ServerStatusEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "{Server.Name}";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> IP: `{Server.IP}`\n> Timeleft: `{Server.Timeleft}`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "👥 Players;{Server.OnlinePlayers}/{Server.MaxPlayers};True|🗺️ Map;{Server.MapName};True";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "{Server.MapImageUrl}";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffad33";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "Last update";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = true;
    [JsonPropertyName("Buttons")] public Buttons Buttons { get; set; } = new();
    [JsonPropertyName("Custom Link Buttons")]
    public List<CustomButtonData> CustomLinkButtons { get; set; } = new()
    {
        new CustomButtonData
        {
            Text = "Our Website",
            URL = "https://example.com",
            Emoji = ":globe_with_meridians:"
        }
    };
    [JsonPropertyName("Players Menu")] public PlayersMenu PlayersMenu { get; set; } = new();
}

public class PlayersMenu
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Menu Name")] public string MenuName { get; set; } = "Select Player";
    [JsonPropertyName("Players Menu Format")] public string PlayersMenuFormat { get; set; } = "{Player.Name} | {Player.Kills}/{Player.Deaths}";
    [JsonPropertyName("Players Menu Description Format")] public string PlayersMenuDescriptionFormat { get; set; } = "{Player.TeamLongName}";
    [JsonPropertyName("Players Menu Emoji")] public string PlayersMenuEmoji { get; set; } = "";
    [JsonPropertyName("Player Not Found Embed")] public PlayersMenuNotFoundEmbed PlayersMenuNotFoundEmbed { get; set; } = new PlayersMenuNotFoundEmbed();
    [JsonPropertyName("Respond Embed")] public PlayersMenuRespondEmbed PlayersMenuRespondEmbed { get; set; } = new PlayersMenuRespondEmbed();
    [JsonPropertyName("Admin Respond Embed")] public PlayersMenuAdminRespondEmbed PlayersMenuAdminRespondEmbed { get; set; } = new PlayersMenuAdminRespondEmbed();
    [JsonPropertyName("Commands Sent Respond Embed")] public PlayersMenuCommandsSentEmbed PlayersMenuCommandsSentEmbed { get; set; } = new PlayersMenuCommandsSentEmbed();

}

public class PlayersMenuNotFoundEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Selected player is no longer connected!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff6600";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class PlayersMenuRespondEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "{Player.Name}";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Player {Player.DiscordPing} is in **{Player.TeamLongName}** Team\n\n> First join: `{Player.FirstJoin}`\n> Played Time: `{Player.PlayedTime}h`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "Kills;{Player.Kills};true|Deaths;{Player.Deaths};true|Assists;{Player.Assists};true";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#39e600";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Player Stats Button")] public PlayerStatsButton PlayerStatsButton { get; set; } = new();
}

public class PlayersMenuAdminRespondEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "{Player.Name}";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Player {Player.DiscordPing} is in **{Player.TeamLongName}** Team\n\n> First join: `{Player.FirstJoin}`\n> Played Time: `{Player.PlayedTime}h`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "Kills;{Player.Kills};true|Deaths;{Player.Deaths};true|Assists;{Player.Assists};true";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#39e600";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Buttons")]
    public Dictionary<string, AdminButtons> AdminButtons { get; set; } = new()
    {
        {
            "Ban Player", new AdminButtons
            {
                Color = 4,
                Emoji = "",
                ExecuteCommands = new ()
                {
                    "css_ban {Player.SteamID64}"
                }
            }
        },
        {
            "Kick Player", new AdminButtons
            {
                Color = 3,
                Emoji = "",
                ExecuteCommands = new ()
                {
                    "css_kick {Player.UserID}"
                }
            }
        }
    };
    [JsonPropertyName("Player Stats Button")] public PlayerStatsButton PlayerStatsButton { get; set; } = new();
}

public class PlayersMenuCommandsSentEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Commands {COMMANDS} (Total: {COMMANDSCOUNT}), were sent on server **{Server.Name}**";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffcc66";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}


public class Buttons
{
    [JsonPropertyName("Join Button")] public JoinButton JoinButton { get; set; } = new();
    [JsonPropertyName("Banlist Button")] public BanlistButton BanlistButton { get; set; } = new();
    [JsonPropertyName("Leaderboard Button")] public LeaderboardButton LeaderboardButton { get; set; } = new();
    [JsonPropertyName("Search Player Stats Button")] public PlayerStatsButton PlayerStatsButton { get; set; } = new();
}

public class JoinButton
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Join Server";
    [JsonPropertyName("Button URL")] public string URL { get; set; } = "{Server.JoinUrl}";
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":rocket:";
}

public class LeaderboardButton
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Server Name")] public string ServerName { get; set; } = "Public";
    [JsonPropertyName("Leaderboard Type")] public string Type { get; set; } = "TOP Players by Points";
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Leaderboard";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 3;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":trophy:";
}

public class PlayerStatsButton
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Server Name")] public string ServerName { get; set; } = "Public";
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Players Stats";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 1;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":bar_chart:";
}

public class BanlistButton
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Banlist";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 4;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":no_entry_sign:";
}
