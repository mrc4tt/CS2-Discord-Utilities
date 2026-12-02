using MySqlConnector;

namespace SkinChanger;

public partial class SkinChanger
{
    public async Task UpdateUserSkins(string server, string steamid, string weaponDefIndex, string paintId, string wear, string seed, string team, string tag, string stattrack)
    {
        try
        {
            if (tag.Equals("empty_tag"))
                tag = "";

            var serverData = storedServers[server];
            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();
                var sqlCmd = @"
                INSERT INTO `wp_player_skins` (`steamid`, `weapon_defindex`, `weapon_team`, `weapon_paint_id`, `weapon_wear`, `weapon_seed`, `weapon_nametag`, `weapon_stattrak`)
                VALUES (@steamid, @weaponDefIndex, @team, @paintId, @wear, @seed, @tag, @stattrack)
                ON DUPLICATE KEY UPDATE 
                    `weapon_paint_id` = VALUES(`weapon_paint_id`),
                    `weapon_wear` = VALUES(`weapon_wear`),
                    `weapon_seed` = VALUES(`weapon_seed`),
                    `weapon_nametag` = VALUES(`weapon_nametag`),
                    `weapon_stattrak` = VALUES(`weapon_stattrak`)";

                var cmd = new MySqlCommand(sqlCmd, connection);
                cmd.Parameters.AddWithValue("@steamid", steamid);
                cmd.Parameters.AddWithValue("@weaponDefIndex", weaponDefIndex);
                cmd.Parameters.AddWithValue("@paintId", paintId);
                cmd.Parameters.AddWithValue("@wear", wear);
                cmd.Parameters.AddWithValue("@seed", seed);
                cmd.Parameters.AddWithValue("@team", team);
                cmd.Parameters.AddWithValue("@stattrack", stattrack);
                cmd.Parameters.AddWithValue("@tag", tag);

                await cmd.ExecuteNonQueryAsync();
            }
            /*var serverData = storedServers[server];
            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();
                var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM `wp_player_skins` WHERE `steamid` = @steamid AND `weapon_defindex` = @weaponDefIndex", connection);
                checkCmd.Parameters.AddWithValue("@steamid", steamid);
                checkCmd.Parameters.AddWithValue("@weaponDefIndex", weaponDefIndex);

                var count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());

                if (count > 0)
                {
                    var updateCmd = new MySqlCommand("UPDATE `wp_player_skins` SET `weapon_paint_id` = @paintId, `weapon_team` = @team, `weapon_wear` = @wear, `weapon_seed` = @seed, `weapon_nametag` = @tag, `weapon_stattrak` = @stattrack WHERE `steamid` = @steamid AND `weapon_defindex` = @weaponDefIndex", connection);
                    updateCmd.Parameters.AddWithValue("@steamid", steamid);
                    updateCmd.Parameters.AddWithValue("@weaponDefIndex", weaponDefIndex);
                    updateCmd.Parameters.AddWithValue("@paintId", paintId);
                    updateCmd.Parameters.AddWithValue("@wear", wear);
                    updateCmd.Parameters.AddWithValue("@seed", seed);
                    updateCmd.Parameters.AddWithValue("@team", team);
                    updateCmd.Parameters.AddWithValue("@stattrack", stattrack);
                    updateCmd.Parameters.AddWithValue("@tag", tag);

                    await updateCmd.ExecuteNonQueryAsync();
                }
                else
                {
                    var insertCmd = new MySqlCommand("INSERT INTO `wp_player_skins` (`steamid`, `weapon_defindex`, `weapon_team`, `weapon_paint_id`, `weapon_wear`, `weapon_seed`, `weapon_nametag`, `weapon_stattrak`) VALUES (@steamid, @weaponDefIndex, @team, @paintId, @wear, @seed, @tag, @stattrack)", connection);
                    insertCmd.Parameters.AddWithValue("@steamid", steamid);
                    insertCmd.Parameters.AddWithValue("@weaponDefIndex", weaponDefIndex);
                    insertCmd.Parameters.AddWithValue("@paintId", paintId);
                    insertCmd.Parameters.AddWithValue("@wear", wear);
                    insertCmd.Parameters.AddWithValue("@seed", seed);
                    insertCmd.Parameters.AddWithValue("@team", team);
                    insertCmd.Parameters.AddWithValue("@stattrack", stattrack);
                    insertCmd.Parameters.AddWithValue("@tag", tag);

                    await insertCmd.ExecuteNonQueryAsync();
                }
            }*/
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while updating Weapon Skins: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Weapon Skins: {ex.Message}");
        }
    }

    public async Task UpdateKnifeOrGloves(string steamid, string server, bool isKnife, string value, string team)
    {
        try
        {
            var serverData = storedServers[server];
            var sqlCheck = isKnife ? "SELECT COUNT(*) FROM wp_player_knife WHERE steamid = @steamid AND weapon_team = @team" : "SELECT COUNT(*) FROM wp_player_gloves WHERE steamid = @steamid AND weapon_team = @team";
            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();
                var checkCmd = new MySqlCommand(sqlCheck, connection);
                checkCmd.Parameters.AddWithValue("@steamid", steamid);
                checkCmd.Parameters.AddWithValue("@team", team);
                var count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());

                if (count > 0)
                {
                    var sqlCmd = isKnife ? "UPDATE wp_player_knife SET knife = @value, `weapon_team` = @team WHERE steamid = @steamid AND weapon_team = @team" : "UPDATE wp_player_gloves SET weapon_defindex = @value, `weapon_team` = @team WHERE steamid = @steamid AND weapon_team = @team";

                    var updateCmd = new MySqlCommand(sqlCmd, connection);
                    updateCmd.Parameters.AddWithValue("@steamid", steamid);
                    updateCmd.Parameters.AddWithValue("@value", value);
                    updateCmd.Parameters.AddWithValue("@team", team);

                    await updateCmd.ExecuteNonQueryAsync();
                }
                else
                {
                    var sqlCmd = isKnife ? "INSERT INTO wp_player_knife (steamid, knife, weapon_team) VALUES (@steamid, @value, @team)" : "INSERT INTO wp_player_gloves (steamid, weapon_defindex, weapon_team) VALUES (@steamid, @value, @team)";

                    var insertCmd = new MySqlCommand(sqlCmd, connection);
                    insertCmd.Parameters.AddWithValue("@steamid", steamid);
                    insertCmd.Parameters.AddWithValue("@value", value);
                    insertCmd.Parameters.AddWithValue("@team", team);

                    await insertCmd.ExecuteNonQueryAsync();
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while updating Knifes or Gloves: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Knifes or Gloves: {ex.Message}");
        }
    }

    public async Task UpdateAgent(string steamid, string server, string? agentCT, string? agentT)
    {
        try
        {
            var serverData = storedServers[server];
            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();

                var sqlCommandText = @"
                                        INSERT INTO wp_player_agents (steamid, agent_ct, agent_t)
                                        VALUES(@steamid, 
                                            CASE WHEN @agent_ct IS NULL THEN agent_ct ELSE @agent_ct END, 
                                            CASE WHEN @agent_t IS NULL THEN agent_t ELSE @agent_t END)
                                        ON DUPLICATE KEY UPDATE
                                        agent_ct = CASE WHEN @agent_ct IS NULL THEN agent_ct ELSE @agent_ct END,
                                        agent_t = CASE WHEN @agent_t IS NULL THEN agent_t ELSE @agent_t END";

                var sqlCommand = new MySqlCommand(sqlCommandText, connection);

                sqlCommand.Parameters.AddWithValue("@steamid", steamid);
                sqlCommand.Parameters.AddWithValue("@agent_ct", (object?)agentCT ?? DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@agent_t", (object?)agentT ?? DBNull.Value);

                await sqlCommand.ExecuteNonQueryAsync();
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while updating Agents: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while updating Agents: {ex.Message}");
        }
    }
}