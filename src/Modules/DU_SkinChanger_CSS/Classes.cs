using System.Text.Json.Serialization;

namespace SkinChanger;

public partial class SkinChanger
{
    public class SkinData
    {
        public string PaintIndex { get; set; } = "";
        public string RarityColor { get; set; } = "";
        public string RarityName { get; set; } = "";
        public string Image { get; set; } = "";
    }

    public class WeaponSkins
    {
        public string DefIndex { get; set; } = "";
        public string WeaponName { get; set; } = "";
        public Dictionary<string, SkinData> Skins { get; set; } = new();
    }

    public class KnifeAndGloveData
    {
        public string DefIndex { get; set; } = "";
        public string WeaponName { get; set; } = "";
    }

    public class AgentsData
    {
        public string AgentId { get; set; } = "";
        public string Model { get; set; } = "";
        public string RarityColor { get; set; } = "";
        public string RarityName { get; set; } = "";
        public string Image { get; set; } = "";
    }

    public Dictionary<string, Dictionary<string, WeaponSkins>> SkinsList = new();
    public Dictionary<string, KnifeAndGloveData> KnifesAndGloves = new();
    public Dictionary<string, Dictionary<string,AgentsData>> Agents = new();
    public Dictionary<string, ServerData> storedServers = new();

    public class ServerData
    {
        public required DatabaseData Database { get; set; }
        /*public required string SteamIdColumn { get; set; }
        public required string NameColumn { get; set; }
        public required int SearchType { get; set; }
        public required List<string> Tables { get; set; }
        public required List<string> StoredData { get; set; }*/
    }

    public class DatabaseData
    {
        [JsonPropertyName("Host")] public string Host { get; set; } = "";
        [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
        [JsonPropertyName("User")] public string User { get; set; } = "";
        [JsonPropertyName("Database")] public string Database { get; set; } = "";
        [JsonPropertyName("Password")] public string Password { get; set; } = "";
    }
}