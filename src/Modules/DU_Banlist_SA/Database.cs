using System.Text;
using CounterStrikeSharp.API;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;

namespace Banlist;

public partial class Banlist
{
    public MySqlConnection GetConnection()
    {
        MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
        {
            Server = Config.DatabaseData.Host,
            Port = (uint)Config.DatabaseData.Port,
            UserID = Config.DatabaseData.User,
            Database = Config.DatabaseData.Database,
            Password = Config.DatabaseData.Password,
            Pooling = true
        };
        return new MySqlConnection(builder.ConnectionString);
    }

    /*public async Task LoadAdmins()
    {
        AdminsList.Clear();
        try
        {
            var connection = GetConnection();
            using (var command = new MySqlCommand("SELECT player_name, player_steamid FROM sa_admins", connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var SteamID = reader["player_steamid"].ToString();
                        var Name = reader["player_name"].ToString();
                        if (!string.IsNullOrEmpty(SteamID) && !string.IsNullOrEmpty(Name) && !AdminsList.ContainsKey(SteamID))
                        {
                            AdminsList.Add(SteamID.ToString(), Name.ToString());
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading admins from database: {ex.Message}", MessageType.Error);
        }
    }*/

    public async Task LoadServers()
    {
        ServersList.Clear();
        try
        {
            var connection = GetConnection();
            await connection.OpenAsync();
            using (var command = new MySqlCommand("SELECT id, hostname FROM sa_servers", connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var Id = reader.GetInt16("id");
                        var Name = reader.GetString("hostname");
                        if (!string.IsNullOrEmpty(Name))
                        {
                            ServersList[Id] = Name;
                        }
                    }
                }
            }

            if (!ServersList.ContainsKey(0))
                ServersList.Add(0, "NULL");
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading admins from database: {ex.Message}", MessageType.Error);
        }
    }

    public async Task<BanData?> GetBanData(string banId)
    {
        try
        {
            BanData? banData = null;
            string sqlCmd = "SELECT * FROM sa_bans WHERE id = @banId;";
            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                cmd.Parameters.AddWithValue("@banId", banId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        banData = new BanData
                        {
                            Id = reader.GetInt16("id"),
                            PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                            PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                            PlayerIP = reader["player_ip"] != DBNull.Value ? reader.GetString("player_ip") : Config.MenuTranslations.PlayerIPNULL,
                            AdminName = reader.GetString("admin_name"),
                            AdminSteamId = reader.GetString("admin_steamid"),
                            Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                            Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                            Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                            Reason = reader.GetString("reason"),
                            ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                            UnbanId = reader["unban_id"] != DBNull.Value ? reader.GetInt16("unban_id") : 0,
                            Status = ParseStatus(reader["status"].ToString())
                        };
                    }
                }
            }

            return banData;
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading ban data (GetBanData): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading ban data (GetBanData): {ex.Message}");
        }
    }

    public async Task<BanData?> GetMuteData(string muteId)
    {
        try
        {
            BanData? muteData = null;
            string sqlCmd = "SELECT * FROM sa_mutes WHERE id = @muteId;";
            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                cmd.Parameters.AddWithValue("@muteId", muteId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        muteData = new BanData
                        {
                            Id = reader.GetInt16("id"),
                            PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                            PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                            PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                            AdminName = reader.GetString("admin_name"),
                            AdminSteamId = reader.GetString("admin_steamid"),
                            Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                            Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                            Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                            Reason = reader.GetString("reason"),
                            ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                            UnbanId = reader["unmute_id"] != DBNull.Value ? reader.GetInt16("unmute_id") : 0,
                            Status = ParseStatus(reader["status"].ToString()),
                            MuteType = ParseMuteType(reader["type"].ToString())
                        };
                    }
                }
            }

            return muteData;
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading ban data (GetBanData): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading ban data (GetBanData): {ex.Message}");
        }
    }

    public async Task<(List<BanData>, List<BanData>)> GetPlayerPunishments(string steamId)
    {
        List<BanData> Bans = new();
        List<BanData> Mutes = new();
        try
        {
            string sqlCmd = @"
                    SELECT *, 'ban' as punishment_type FROM sa_bans WHERE player_steamid = @steamId;
                    SELECT *, 'mute' as punishment_type FROM sa_mutes WHERE player_steamid = @steamId";

            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                cmd.Parameters.AddWithValue("@steamId", steamId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Bans.Add(new BanData
                        {
                            Id = reader.GetInt16("id"),
                            PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                            PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                            PlayerIP = reader["player_ip"] != DBNull.Value ? reader.GetString("player_ip") : Config.MenuTranslations.PlayerIPNULL,
                            AdminName = reader.GetString("admin_name"),
                            AdminSteamId = reader.GetString("admin_steamid"),
                            Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                            Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                            Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                            Reason = reader.GetString("reason"),
                            ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                            UnbanId = reader["unban_id"] != DBNull.Value ? reader.GetInt16("unban_id") : 0,
                            Status = ParseStatus(reader["status"].ToString())
                        });
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                                Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                                UnbanId = reader["unmute_id"] != DBNull.Value ? reader.GetInt16("unmute_id") : 0,
                                Status = ParseStatus(reader["status"].ToString()),
                                MuteType = ParseMuteType(reader["type"].ToString())
                            });
                        }
                    }
                }
            }

            return (Bans, Mutes);
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading player punishments (GetPlayerPunishments): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading player punishments (GetPlayerPunishments): {ex.Message}");
        }
    }

    public async Task<(List<BanData>, int, List<BanData>, int)> GetLastPunishments()
    {
        List<BanData> Bans = new();
        List<BanData> Mutes = new();
        int totalBans = 0;
        int totalMutes = 0;

        try
        {
            string sqlCmd = @"
                SELECT COUNT(*) FROM sa_bans;
                SELECT COUNT(*) FROM sa_mutes;
                SELECT *, 'ban' as punishment_type 
                FROM sa_bans 
                ORDER BY created DESC 
                LIMIT 25;
                SELECT *, 'mute' as punishment_type 
                FROM sa_mutes 
                ORDER BY created DESC 
                LIMIT 25;";

            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        totalBans = reader.GetInt32(0);
                    }

                    if (await reader.NextResultAsync() && await reader.ReadAsync())
                    {
                        totalMutes = reader.GetInt32(0);
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Bans.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = reader["player_ip"] != DBNull.Value ? reader.GetString("player_ip") : Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                                Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                                UnbanId = reader["unban_id"] != DBNull.Value ? reader.GetInt16("unban_id") : 0,
                                Status = ParseStatus(reader["status"].ToString())
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["player_name"] != DBNull.Value ? reader.GetString("player_name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["player_steamid"] != DBNull.Value ? reader.GetString("player_steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = reader.GetDateTime("created").ToString(Config.DateTimeFormat),
                                Ends = reader["ends"] != DBNull.Value ? reader.GetDateTime("ends").ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerName = reader["server_id"] != DBNull.Value ? ServersList[reader.GetInt16("server_id")] : ServersList[0],
                                UnbanId = reader["unmute_id"] != DBNull.Value ? reader.GetInt16("unmute_id") : 0,
                                Status = ParseStatus(reader["status"].ToString()),
                                MuteType = ParseMuteType(reader["type"].ToString())
                            });
                        }
                    }
                }
            }

            return (Bans, totalBans, Mutes, totalMutes);
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading last punishments (GetLastPunishments): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading last punishments (GetLastPunishments): {ex.Message}");
        }
    }

    public async Task<Dictionary<string, string>> SearchPlayersByName(string tableName, string searchedName)
    {
        try
        {
            var results = new Dictionary<string, string>();
            var connection = GetConnection();
            await connection.OpenAsync();
            string query = $"SELECT player_name, player_steamid FROM {tableName} WHERE player_name LIKE @searchedName";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchedName", "%" + searchedName + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        string name = reader.GetString("player_name");
                        string steamId = reader.GetString("player_steamid");
                        results[steamId] = name;
                    }
                }
            }
            return results;
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while searching players by name: '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while searching players by name: {ex.Message}");
        }
    }

    private Status ParseStatus(string? status)
    {
        return status switch
        {
            "ACTIVE" => Status.ACTIVE,
            "UNBANNED" => Status.UNBANNED,
            "EXPIRED" => Status.EXPIRED,
            _ => throw new ArgumentException("Unknown ban status value")
        };
    }

    private MuteType ParseMuteType(string? status)
    {
        return status switch
        {
            "GAG" => MuteType.GAG,
            "MUTE" => MuteType.MUTE,
            "SILENCE" => MuteType.SILENCE,
            _ => throw new ArgumentException("Unknown mute type value")
        };
    }





    /*public async Task SearchPlayerPunishmentsBySteamId(string steamId, string server, int interactionId)
    {
        List<string> topPlayers = new List<string>();
        try
        {
            string sqlCmd = $"SELECT * FROM {server.SortingData.Table} ORDER BY {server.SortingData.SortedValue}";
            using (var command = new MySqlCommand(sqlCmd, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var steamIdValue = reader[server.SortingData.SteamIdColumn];
                        if (steamIdValue != null)
                        {
                            var steamId = steamIdValue.ToString();
                            if (!string.IsNullOrEmpty(steamId) && !topPlayers.Contains(steamId))
                                topPlayers.Add(steamId);
                        }
                    }
                }
            }
            return topPlayers;
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading top players: {ex.Message}", MessageType.Error);
            return topPlayers;
        }
    }*/
}