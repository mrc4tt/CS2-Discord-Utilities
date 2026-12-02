using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;

namespace FaceitRoles;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Faceit API Key")] public string FaceitKey { get; set; } = "";

    [JsonPropertyName("Ranks and Roles")]
    public Dictionary<string, string> RanksAndRoles { get; set; } = new Dictionary<string, string>()
    {
        { "1", "ROLE ID" },
        { "2", "ROLE ID" },
        { "3", "ROLE ID" },
        { "4", "ROLE ID" },
        { "5", "ROLE ID" },
        { "6", "ROLE ID" },
        { "7", "ROLE ID" },
        { "8", "ROLE ID" },
        { "9", "ROLE ID" },
        { "10", "ROLE ID" }
    };
}