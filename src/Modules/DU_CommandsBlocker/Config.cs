using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static CommandsBlocker.CommandsBlocker;

namespace CommandsBlocker;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Not Linked Message")] public string NotLinkedMessage { get; set; } = "{darkred}[!]{default} You must have a linked Discord account to use this command! ({green}/link{default})";

    [JsonPropertyName("Blocked Commands")]
    public Dictionary<string, commandData> BlockedCommands { get; set; } = new Dictionary<string, commandData>()
    {
        { "ws", new commandData { Roles = new List<string> { }, NoPermisionText = "" } },
        { "knife", new commandData { Roles = new List<string> { "YOUR ROLE ID" }, NoPermisionText = "{darkred}[!]{default} You do not have permission to use the knife command." } },
        { "ban", new commandData { Roles = new List<string> { "ADMIN ROLE ID", "OWNER ROLE ID" }, NoPermisionText = "{darkred}[!]{default} You do not have permission to use the ban command." } }
    };
}