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

    public async Task<BanData?> GetPunishmentData(string punishmentId, string table)
    {
        try
        {
            BanData? muteData = null;
            string sqlCmd = $"SELECT * FROM {table} WHERE id = @punishmentId;";
            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                cmd.Parameters.AddWithValue("@punishmentId", punishmentId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                        var ends = reader.GetInt32("end");

                        muteData = new BanData
                        {
                            Id = reader.GetInt16("id"),
                            PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                            PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                            PlayerIP = table.Equals("iks_bans") ? reader["ip"] != DBNull.Value ? reader.GetString("ip") : Config.MenuTranslations.PlayerIPNULL : Config.MenuTranslations.PlayerIPNULL,
                            AdminName = reader.GetString("adminName"),
                            AdminSteamId = reader.GetString("adminsid"),
                            Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                            Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                            Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                            Reason = reader.GetString("reason"),
                            ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                            Status = ParseStatus(ends, unbanned)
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

    public async Task<(List<BanData>, List<BanData>, List<BanData>)> GetPlayerPunishments(string steamId)
    {
        List<BanData> Bans = new();
        List<BanData> Mutes = new();
        List<BanData> Gags = new();
        try
        {
            string sqlCmd = @"
                    SELECT *, 'ban' as punishment_type FROM iks_bans WHERE sid = @steamId LIMIT 25;
                    SELECT *, 'mute' as punishment_type FROM iks_mutes WHERE sid = @steamId LIMIT 25;
                    SELECT *, 'gag' as punishment_type FROM iks_gags WHERE sid = @steamId LIMIT 25";

            var connection = GetConnection();
            await connection.OpenAsync();
            using (var cmd = new MySqlCommand(sqlCmd, connection))
            {
                cmd.Parameters.AddWithValue("@steamId", steamId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Bans.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = reader["ip"] != DBNull.Value ? reader.GetString("ip") : Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Gags.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }
                }
            }

            return (Bans, Mutes, Gags);
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading player punishments (GetPlayerPunishments): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading player punishments (GetPlayerPunishments): {ex.Message}");
        }
    }

    public async Task<(List<BanData>, int, List<BanData>, int, List<BanData>, int)> GetLastPunishments()
    {
        List<BanData> Bans = new();
        List<BanData> Mutes = new();
        List<BanData> Gags = new();
        int totalBans = 0;
        int totalMutes = 0;
        int totalGags = 0;

        try
        {
            string sqlCmd = @"
                SELECT COUNT(*) FROM iks_bans;
                SELECT COUNT(*) FROM iks_mutes;
                SELECT COUNT(*) FROM iks_gags;
                SELECT *, 'ban' as punishment_type 
                FROM iks_bans 
                ORDER BY created DESC 
                LIMIT 25;
                SELECT *, 'mute' as punishment_type 
                FROM iks_mutes 
                ORDER BY created DESC 
                LIMIT 25;
                SELECT *, 'gag' as punishment_type 
                FROM iks_gags 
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
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Bans.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = reader["ip"] != DBNull.Value ? reader.GetString("ip") : Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var unbanned = reader.GetInt16("Unbanned") == 0 ? false : true;
                            var ends = reader.GetInt32("end");

                            Gags.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["sid"] != DBNull.Value ? reader.GetString("sid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                PlayerIP = Config.MenuTranslations.PlayerIPNULL,
                                AdminName = reader.GetString("adminName"),
                                AdminSteamId = reader.GetString("adminsid"),
                                Duration = reader.GetInt16("time") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("time")),
                                Created = GetPunishmentDateTime(reader.GetInt32("created")).ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                ServerID = reader["server_id"] != DBNull.Value ? reader.GetInt16("server_id") : 0,
                                Status = ParseStatus(ends, unbanned)
                            });
                        }
                    }
                }
            }

            return (Bans, totalBans, Mutes, totalMutes, Gags, totalGags);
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
            string query = $"SELECT name, sid FROM {tableName} WHERE name LIKE @searchedName";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchedName", "%" + searchedName + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        string name = reader.GetString("name");
                        string steamId = reader.GetString("sid");

                        if (!results.ContainsKey(name))
                        {
                            results.Add(steamId, name);
                        }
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

    private Status ParseStatus(int ends, bool unbanned)
    {
        if (unbanned)
            return Status.UNBANNED;

        var date = GetPunishmentDateTime(ends);
        return DateTime.Now > date ? Status.EXPIRED : Status.ACTIVE;
    }
}