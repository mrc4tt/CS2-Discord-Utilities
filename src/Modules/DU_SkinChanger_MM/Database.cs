using System.Text;
using MySqlConnector;

namespace SkinChanger;

public partial class SkinChanger
{
    public async Task LoadServersList()
    {
        storedServers.Clear();
        try
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                var sqlCmd = new MySqlCommand("SELECT * FROM `sc_servers`", connection);
                using (var command = sqlCmd)
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var id = reader.GetInt32("id").ToString();
                            var name = reader.GetString("name");
                            storedServers[name] = id;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading Servers List: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Weapon Skins: {ex.Message}");
        }
    }

    public async Task<int> GetPlayerId(string steamId, string name)
    {
        try
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                int playerId = -1;
                using (var command = new MySqlCommand("SELECT id FROM sc_player WHERE steamid = @steamid", connection))
                {
                    command.Parameters.AddWithValue("@steamid", steamId);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            playerId = reader.GetInt32("id");
                        }
                    }
                }

                if (playerId == -1)
                {
                    using (var command = new MySqlCommand("INSERT INTO sc_player (name, steamid) VALUES (@name, @steamid); SELECT LAST_INSERT_ID();", connection))
                    {
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@steamid", steamId);

                        playerId = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }
                return playerId;
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading Player ID: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Player ID: {ex.Message}");
        }
    }

    public async Task UpdateSkins(string serverId, string steamId, string userName, int team, string weaponIndex, string stattrack, string skinData, string tag)
    {
        try
        {
            var playerId = await GetPlayerId(steamId, userName);
            if (tag.Equals("empty_tag"))
                tag = "";

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string checkCmdText = "SELECT COUNT(*) FROM sc_skins WHERE player_id = @playerId AND server_id = @serverId AND team = @team AND weapon_index = @weaponIndex";
                using (var checkCommand = new MySqlCommand(checkCmdText, connection))
                {
                    checkCommand.Parameters.AddWithValue("@playerId", playerId);
                    checkCommand.Parameters.AddWithValue("@serverId", serverId);
                    checkCommand.Parameters.AddWithValue("@team", team);
                    checkCommand.Parameters.AddWithValue("@weaponIndex", weaponIndex);

                    var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    if (count > 0)
                    {
                        string updateCmdText = "UPDATE sc_skins SET stattrack = @stattrack, skin = @skin, tag = @tag WHERE player_id = @playerId AND server_id = @serverId AND team = @team AND weapon_index = @weaponIndex";
                        using (var updateCommand = new MySqlCommand(updateCmdText, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@stattrack", stattrack);
                            updateCommand.Parameters.AddWithValue("@skin", skinData);
                            updateCommand.Parameters.AddWithValue("@tag", tag);
                            updateCommand.Parameters.AddWithValue("@playerId", playerId);
                            updateCommand.Parameters.AddWithValue("@serverId", serverId);
                            updateCommand.Parameters.AddWithValue("@team", team);
                            updateCommand.Parameters.AddWithValue("@weaponIndex", weaponIndex);

                            await updateCommand.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        string insertCmdText = "INSERT INTO sc_skins (player_id, server_id, team, weapon_index, stattrack, skin, tag) VALUES (@playerId, @serverId, @team, @weaponIndex, @stattrack, @skin, @tag)";
                        using (var insertCommand = new MySqlCommand(insertCmdText, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@playerId", playerId);
                            insertCommand.Parameters.AddWithValue("@serverId", serverId);
                            insertCommand.Parameters.AddWithValue("@team", team);
                            insertCommand.Parameters.AddWithValue("@weaponIndex", weaponIndex);
                            insertCommand.Parameters.AddWithValue("@stattrack", stattrack);
                            insertCommand.Parameters.AddWithValue("@skin", skinData);
                            insertCommand.Parameters.AddWithValue("@tag", tag);

                            await insertCommand.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while updating Skins: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Skins: {ex.Message}");
        }
    }

    public async Task UpdateItems(string serverId, string steamId, string userName, string itemType, int team, string defIndex)
    {
        try
        {
            var playerId = await GetPlayerId(steamId, userName);
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string checkCmdText = "SELECT COUNT(*) FROM sc_items WHERE player_id = @playerId AND server_id = @serverId AND team = @team;";
                using (var checkCommand = new MySqlCommand(checkCmdText, connection))
                {
                    checkCommand.Parameters.AddWithValue("@playerId", playerId);
                    checkCommand.Parameters.AddWithValue("@serverId", serverId);
                    checkCommand.Parameters.AddWithValue("@team", team);
                    var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    if (count == 0)
                    {
                        var sqlCmd = $"INSERT INTO `sc_items` (`player_id`, `server_id`, `team`, `{itemType}`) VALUES (@playerId, @serverId, @team, @defIndex);";
                        using (var command = new MySqlCommand(sqlCmd.ToString(), connection))
                        {
                            command.Parameters.AddWithValue("@playerId", playerId);
                            command.Parameters.AddWithValue("@serverId", serverId);
                            command.Parameters.AddWithValue("@team", team);
                            command.Parameters.AddWithValue("@defIndex", defIndex);
                            await command.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        string sqlCmd = $"UPDATE sc_items SET {itemType} = @defIndex WHERE player_id = @playerId AND server_id = @serverId AND team = @team";
                        //Console.WriteLine($"UPDATE sc_items SET {itemType} = @{defIndex} WHERE player_id = @{playerId} AND server_id = @{serverId} AND team = @{team}");
                        using (var command = new MySqlCommand(sqlCmd, connection))
                        {
                            command.Parameters.AddWithValue("@playerId", playerId);
                            command.Parameters.AddWithValue("@serverId", serverId);
                            command.Parameters.AddWithValue("@team", team);
                            command.Parameters.AddWithValue("@defIndex", defIndex);
                            await command.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while updating Items: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Items: {ex.Message}");
        }
    }
}