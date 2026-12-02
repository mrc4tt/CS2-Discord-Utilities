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
                        var ends = reader.GetInt32("end");
                        var created = GetPunishmentDateTime(reader.GetInt32("created"));

                        muteData = new BanData
                        {
                            Id = reader.GetInt16("id"),
                            PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                            PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                            AdminName = reader.GetString("admin_name"),
                            AdminSteamId = reader.GetString("admin_steamid"),
                            Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                            Created = created.ToString(Config.DateTimeFormat),
                            Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                            Reason = reader.GetString("reason"),
                            Status = ParseStatus(ends)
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
                    SELECT *, 'ban' as punishment_type FROM as_bans WHERE steamid = @steamId LIMIT 25;
                    SELECT *, 'mute' as punishment_type FROM as_mutes WHERE steamid = @steamId LIMIT 25;
                    SELECT *, 'gag' as punishment_type FROM as_gags WHERE steamid = @steamId LIMIT 25";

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
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Bans.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Gags.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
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
                SELECT COUNT(*) FROM as_bans;
                SELECT COUNT(*) FROM as_mutes;
                SELECT COUNT(*) FROM as_gags;
                SELECT *, 'ban' as punishment_type 
                FROM as_bans 
                ORDER BY created DESC 
                LIMIT 25;
                SELECT *, 'mute' as punishment_type 
                FROM as_mutes 
                ORDER BY created DESC 
                LIMIT 25;
                SELECT *, 'gag' as punishment_type 
                FROM as_gags 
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
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Bans.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Mutes.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var ends = reader.GetInt32("end");
                            var created = GetPunishmentDateTime(reader.GetInt32("created"));

                            Gags.Add(new BanData
                            {
                                Id = reader.GetInt16("id"),
                                PlayerName = reader["name"] != DBNull.Value ? reader.GetString("name") : Config.MenuTranslations.PlayerNameNULL,
                                PlayerSteamId = reader["steamid"] != DBNull.Value ? reader.GetString("steamid") : Config.MenuTranslations.PlayerSteamIDNULL,
                                AdminName = reader.GetString("admin_name"),
                                AdminSteamId = reader.GetString("admin_steamid"),
                                Duration = reader.GetInt16("duration") == 0 ? Config.MenuTranslations.Permanent : GetPunishmentDuration(reader.GetInt16("duration")),
                                Created = created.ToString(Config.DateTimeFormat),
                                Ends = ends > 0 ? ends.ToString(Config.DateTimeFormat) : Config.MenuTranslations.Permanent,
                                Reason = reader.GetString("reason"),
                                Status = ParseStatus(ends)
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

    private Status ParseStatus(int ends)
    {
        if (ends == 0)
            return Status.ACTIVE;

        var date = GetPunishmentDateTime(ends);
        return DateTime.Now > date ? Status.EXPIRED : Status.ACTIVE;
    }
}