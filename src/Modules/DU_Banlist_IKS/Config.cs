using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;

namespace Banlist;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Date Time Format")] public string DateTimeFormat { get; set; } = "yyyy-MM-dd HH:mm:ss";
    [JsonPropertyName("Database Connection")] public DatabaseData DatabaseData { get; set; } = new();
    [JsonPropertyName("Banlist Command")] public BanlistCommand BanlistCommand { get; set; } = new();
    [JsonPropertyName("Punishments Command")] public PunishmentsCommand PunishmentsCommand { get; set; } = new();
    [JsonPropertyName("Response Embeds")] public ResponseEmbeds ResponseEmbeds { get; set; } = new();
    [JsonPropertyName("Menu Translations")] public MenuTranslations MenuTranslations { get; set; } = new();
    [JsonPropertyName("Status Emoji")] public StatusEmoji StatusEmoji { get; set; } = new();
}

public class MenuTranslations
{
    [JsonPropertyName("Select Ban")] public string SelectBan { get; set; } = "Select a ban";
    [JsonPropertyName("Select Mute")] public string SelectMute { get; set; } = "Select a mute";
    [JsonPropertyName("Select Player")] public string SelectPlayer { get; set; } = "Select a player";
    [JsonPropertyName("Permanent")] public string Permanent { get; set; } = "PERMANENT";
    [JsonPropertyName("Player Name Not Found")] public string PlayerNameNULL { get; set; } = "NULL";
    [JsonPropertyName("Player SteamID Not Found")] public string PlayerSteamIDNULL { get; set; } = "NULL";
    [JsonPropertyName("Player IP Not Found")] public string PlayerIPNULL { get; set; } = "NULL";
    [JsonPropertyName("Minutes")] public string Minutes { get; set; } = "Minutes";
    [JsonPropertyName("Hours")] public string Hours { get; set; } = "Hour/s";
    [JsonPropertyName("Days")] public string Days { get; set; } = "Day/s";
    [JsonPropertyName("Active")] public string Active { get; set; } = "Active";
    [JsonPropertyName("Expired")] public string Expired { get; set; } = "Expired";
    [JsonPropertyName("Unbanned")] public string Unbanned { get; set; } = "Unbanned";
}

public class StatusEmoji
{
    [JsonPropertyName("Active")] public string Active { get; set; } = ":red_circle:";
    [JsonPropertyName("Expired")] public string Expired { get; set; } = ":green_circle:";
    [JsonPropertyName("Unbanned")] public string Unbanned { get; set; } = ":yellow_circle:";
}

public class DatabaseData
{
    [JsonPropertyName("Host")] public string Host { get; set; } = "";
    [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
    [JsonPropertyName("User")] public string User { get; set; } = "";
    [JsonPropertyName("Database")] public string Database { get; set; } = "";
    [JsonPropertyName("Password")] public string Password { get; set; } = "";
}

public class AutoUpdateBanlistMessage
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

public class BanlistCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Roles")] public List<string> Roles { get; set; } = new();
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "banlist";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "View all players punishments";
}

public class PunishmentsCommand
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Required Roles")] public List<string> Roles { get; set; } = new();
    [JsonPropertyName("Command Name")] public string Name { get; set; } = "punishments";
    [JsonPropertyName("Command Description")] public string Description { get; set; } = "Search a player's punishments";
    [JsonPropertyName("Search By Name Option")] public SearchCommandNameOption SearchCommandNameOption { get; set; } = new();
    [JsonPropertyName("Search By SteamID Option")] public SearchCommandSteamdIdOption SearchCommandSteamdIdOption { get; set; } = new();
    [JsonPropertyName("Search By Discord User Option")] public SearchCommandDiscordUserOption SearchCommandDiscordUserOption { get; set; } = new();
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

public class ResponseEmbeds
{
    [JsonPropertyName("Display Ban Data")] public DisplayBanData DisplayBanData { get; set; } = new();
    [JsonPropertyName("Display Mute Data")] public DisplayMuteData DisplayMuteData { get; set; } = new();
    [JsonPropertyName("Display Gag Data")] public DisplayGagData DisplayGagData { get; set; } = new();
    [JsonPropertyName("Last Punishments")] public LastPunishments LastPunishments { get; set; } = new();
    [JsonPropertyName("Player Punishments")] public PlayerPunishments PlayerPunishments { get; set; } = new();
    [JsonPropertyName("Player Has No Punishments")] public PlayerHasNoPunishments PlayerHasNoPunishments { get; set; } = new();
    [JsonPropertyName("Results Found")] public ResultsFound ResultsFound { get; set; } = new();
    [JsonPropertyName("No Results Found")] public NoResultsFound NoResultsFound { get; set; } = new();
    [JsonPropertyName("Missing Permissions")] public MissingPermissions MissingPermissions { get; set; } = new();
    [JsonPropertyName("Player Is Not Linked")] public PlayerIsNotLinked PlayerIsNotLinked { get; set; } = new();
    [JsonPropertyName("Invalid Format")] public InvalidFormat InvalidFormat { get; set; } = new();
}

public class ResultsFound
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Multiple results were found for `{VALUE}` (Results: {TOTALRESULTS})\n\n> ⬇️ Select a player from the list below ⬇️";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffcc00";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class NoResultsFound
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> No results found for `{VALUE}`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff0000";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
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

public class DisplayBanData
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "Ban Info";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> 👤 Player: **{BAN_PLAYERNAME}** `{BAN_PLAYERSTEAMID}`\n> 📝 Reason: `{BAN_REASON}`\n\n";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "🛡️ Admin;[`{BAN_ADMINNAME}`](http://steamcommunity.com/profiles/{BAN_ADMINSTEAMID});true|🕒 Duration;`{BAN_DURATION}`;true|Created;`{BAN_CREATED}`;false|Ends;`{BAN_ENDS}`;true|Status;`{BAN_STATUS}` {BAN_STATUSEMOJI};true";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff5050";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    //[JsonPropertyName("Unban Button")] public UnbanButton UnbanButton { get; set; } = new();
}

/*public class UnbanButton
{
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Unban Player";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 3;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":unlock:";
}*/

public class DisplayGagData
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "Gag Info";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> 👤 Player: **{GAG_PLAYERNAME}** `{GAG_PLAYERSTEAMID}`\n> 📝 Reason: `{GAG_REASON}`\n\n";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "🛡️ Admin;[`{GAG_ADMINNAME}`](http://steamcommunity.com/profiles/{GAG_ADMINSTEAMID});true|🕒 Duration;`{GAG_DURATION}`;true|Created;`{GAG_CREATED}`;false|Ends;`{GAG_ENDS}`;true|Status;`{GAG_STATUS}` {GAG_STATUSEMOJI};true";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffa366";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class DisplayMuteData
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "Mute Info";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> 👤 Player: **{MUTE_PLAYERNAME}** `{MUTE_PLAYERSTEAMID}`\n> 📝 Reason: `{MUTE_REASON}`\n\n";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "🛡️ Admin;[`{MUTE_ADMINNAME}`](http://steamcommunity.com/profiles/{MUTE_ADMINSTEAMID});true|🕒 Duration;`{MUTE_DURATION}`;true|Created;`{MUTE_CREATED}`;false|Ends;`{MUTE_ENDS}`;true|Status;`{MUTE_STATUS}` {MUTE_STATUSEMOJI};true";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffa366";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    //[JsonPropertyName("Unmute Button")] public UnmuteButton UnmuteButton { get; set; } = new();
}

/*public class UnmuteButton
{
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Unmute Player";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 3;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":unlock:";
}*/

public class LastPunishments
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "⛔ Banlist";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Total Bans: `{TOTALBANS}`\n> Total Mutes & Gags: `{TOTALMUTES}`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#66ccff";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Bans Menu")] public LastPunishments_BansMenu LastPunishments_BansMenu { get; set; } = new();
    [JsonPropertyName("Mutes Menu")] public LastPunishments_MutesMenu LastPunishments_MutesMenu { get; set; } = new();
    [JsonPropertyName("Gags Menu")] public LastPunishments_GagsMenu LastPunishments_GagsMenu { get; set; } = new();
}

public class LastPunishments_BansMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{BAN_PLAYERNAME} (Created: {BAN_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {BAN_DURATION} ({BAN_STATUS})";
}

public class LastPunishments_MutesMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{MUTE_PLAYERNAME} (Created: {MUTE_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {MUTE_DURATION} ({MUTE_STATUS})";
}

public class LastPunishments_GagsMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{GAG_PLAYERNAME} (Created: {GAG_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {GAG_DURATION} ({GAG_STATUS})";
}

public class PlayerPunishments
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "⛔ Banlist • Player Punishments";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> SteamID: `{STEAMID}`\n> Total Bans: `{PLAYERBANS}`\n> Total Mutes `{PLAYERMUTES}`\n> Total Gags `{PLAYERGAGS}`\n> Discord: `{DiscordUser.DisplayName}` (<@{DiscordUser.ID}>)";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Bans Menu")] public PlayerPunishments_BansMenu PlayerPunishments_BansMenu { get; set; } = new();
    [JsonPropertyName("Mutes Menu")] public PlayerPunishments_MutesMenu PlayerPunishments_MutesMenu { get; set; } = new();
    [JsonPropertyName("Gags Menu")] public PlayerPunishments_GagsMenu PlayerPunishments_GagsMenu { get; set; } = new();
}

public class PlayerPunishments_BansMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{BAN_PLAYERNAME} (Created: {BAN_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {BAN_DURATION} ({BAN_STATUS})";
}

public class PlayerPunishments_MutesMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{MUTE_PLAYERNAME} (Created: {MUTE_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {MUTE_DURATION} ({MUTE_STATUS})";
}

public class PlayerPunishments_GagsMenu
{
    [JsonPropertyName("Label")] public string Label { get; set; } = "{GAG_PLAYERNAME} (Created: {GAG_CREATED})";
    [JsonPropertyName("Description")] public string Description { get; set; } = "Duration: {GAG_DURATION} ({GAG_STATUS})";
}

public class PlayerHasNoPunishments
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Player with SteamID `{STEAMID}` has no punishments";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff0066";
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