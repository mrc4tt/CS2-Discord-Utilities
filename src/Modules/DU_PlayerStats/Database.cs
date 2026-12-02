using System.Text;
using CounterStrikeSharp.API;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;

namespace PlayerStats;

public partial class PlayerStats
{
    public async Task<Dictionary<string, string>?> GetPlayerStoredDataAsync(MySqlConnection connection, string steamId, string Table, string steamIdColumn, List<string> StoredData)
    {
        var storedData = new Dictionary<string, string>();
        var storedColumns = new HashSet<string>();
        var sqlCommand = new StringBuilder();
        var columns = new StringBuilder();
        foreach (var column in StoredData)
        {
            if (storedColumns.Add(column))
            {
                if (columns.Length > 0)
                    columns.Append(", ");

                columns.Append(column);
            }
        }

        if (columns.Length > 0)
        {
            sqlCommand.Append($"SELECT {columns} FROM `{Table}` WHERE `{steamIdColumn}` = '{steamId}'; ");
        }

        using (var command = new MySqlCommand(sqlCommand.ToString(), connection))
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                int resultSetIndex = 0;
                do
                {
                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            if (storedColumns.Contains(columnName) && !storedData.ContainsKey($"{{{columnName}}}"))
                            {
                                var searchedValue = reader.GetValue(i).ToString();
                                storedData.Add($"{{{columnName}}}", searchedValue == null ? "-" : searchedValue);
                            }
                        }
                    }
                    resultSetIndex++;
                } while (await reader.NextResultAsync());
            }
        }
        return storedData;
    }

    public async Task<Dictionary<string, string>?> GetPlayerStoredDataJSONAsync(MySqlConnection connection, string steamId, string Table, string steamIdColumn, Dictionary<string, List<string>> StoredDataJSON)
    {
        var storedData = new Dictionary<string, string>();
        var sqlCommand = new StringBuilder();
        foreach (var data in StoredDataJSON)
        {
            var storedColumns = new HashSet<string>();
            var columns = new StringBuilder();
            foreach (var value in data.Value)
            {
                if (storedColumns.Add(value))
                {
                    if (columns.Length > 0)
                        columns.Append(", ");

                    columns.Append($"JSON_UNQUOTE(JSON_EXTRACT(`{data.Key}`, '$.{value}')) AS JSON_{value}");
                }
            }
            if (columns.Length > 0)
            {
                sqlCommand.Append($"SELECT {columns} FROM `{Table}` WHERE `{steamIdColumn}` = '{steamId}'; ");
            }
        }

        using (var command = new MySqlCommand(sqlCommand.ToString(), connection))
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                do
                {
                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            if (!storedData.ContainsKey($"{{{columnName}}}"))
                            {
                                var searchedValue = reader.GetValue(i).ToString();
                                storedData.Add($"{{{columnName}}}", searchedValue == null ? "-" : searchedValue);
                            }
                        }
                    }
                } while (await reader.NextResultAsync());
            }
        }
        return storedData;
    }

    public async Task<Dictionary<string, string>?> GetPlayerStoredDataMultipleLinesAsync(MySqlConnection connection, string steamId, string Table, string steamIdColumn, Dictionary<string, Dictionary<string, List<string>>> StoredDataMultipleLines)
    {
        var storedData = new Dictionary<string, string>();
        var sqlCommand = new StringBuilder();
        foreach (var data in StoredDataMultipleLines)
        {
            foreach (var x in data.Value)
            {
                var columns = new StringBuilder();
                columns.Append($"{data.Key} AS `{x.Key}_{data.Key}`");

                foreach (var dataList in x.Value)
                {
                    columns.Append($", {dataList} AS `{x.Key}_{dataList}`");
                }

                if (columns.Length > 0)
                {
                    sqlCommand.Append($"SELECT {columns} FROM `{Table}` WHERE `{steamIdColumn}` = '{steamId}' AND `{data.Key}` = '{x.Key}'; ");
                }
            }
        }

        using (var command = new MySqlCommand(sqlCommand.ToString(), connection))
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                do
                {
                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            if (!storedData.ContainsKey($"{{{columnName}}}"))
                            {
                                var searchedValue = reader.GetValue(i).ToString();
                                storedData.Add($"{{{columnName}}}", searchedValue == null ? "-" : searchedValue);
                            }
                        }
                    }
                } while (await reader.NextResultAsync());
            }
        }
        return storedData;
    }

    public async Task RespondWithStatsBySteamID(string value, string server, int interactionId, bool deleteResponse)
    {
        try
        {
            if (storedServers.TryGetValue(server, out var serverData))
            {
                var customVariables = new Dictionary<string, string>
                {
                    { "{VALUE}", value },
                    { "{SERVER}", server }
                };

                var connection = GetConnection(serverData);
                await connection.OpenAsync();
                bool statsFound = false;
                foreach (var table in serverData.Tables)
                {
                    if (table.Value.StoredData.Count > 0)
                    {
                        var data = await GetPlayerStoredDataAsync(connection, value, table.Key, table.Value.SteamIdColumn, table.Value.StoredData);
                        if (data != null && data.Count > 0)
                        {
                            statsFound = true;
                            foreach (var x in data)
                            {
                                customVariables[x.Key] = x.Value;
                            }
                        }
                    }

                    if (table.Value.StoredDataJSON.Count > 0)
                    {
                        var data = await GetPlayerStoredDataJSONAsync(connection, value, table.Key, table.Value.SteamIdColumn, table.Value.StoredDataJSON);
                        if (data != null && data.Count > 0)
                        {
                            statsFound = true;
                            foreach (var x in data)
                            {
                                customVariables[x.Key] = x.Value;
                            }
                        }
                    }

                    if (table.Value.StoredDataMultipleLines.Count > 0)
                    {
                        var data = await GetPlayerStoredDataMultipleLinesAsync(connection, value, table.Key, table.Value.SteamIdColumn, table.Value.StoredDataMultipleLines);
                        if (data != null && data.Count > 0)
                        {
                            statsFound = true;
                            foreach (var x in data)
                            {
                                customVariables[x.Key] = x.Value;
                            }
                        }
                    }
                }

                var replaceVariablesBuilder = new ReplaceVariables.Builder()
                {
                    CustomVariables = customVariables
                };

                if (statsFound)
                {
                    var StatsFound = Config.Embeds.StatsFound;
                    var StatsFoundEmbed = DiscordUtilities!.GetEmbedBuilderFromConfig(StatsFound, replaceVariablesBuilder);
                    var StatsFoundContent = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsFound.Content, replaceVariablesBuilder);
                    Server.NextFrame(() =>
                    {
                        if (deleteResponse)
                            DiscordUtilities.SendRespondMessageToInteraction(interactionId, StatsFoundContent, StatsFoundEmbed, null, true, Config.Embeds.StatsFound.SilentResponse);
                        else
                            DiscordUtilities.SendRespondMessageToSlashCommand(interactionId, StatsFoundContent, StatsFoundEmbed, null, Config.Embeds.StatsFound.SilentResponse);
                    });
                }
                else
                {
                    var config = Config.Embeds.StatsNotFound;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                    var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsNotFound.Content, replaceVariablesBuilder);
                    Server.NextFrame(() =>
                    {
                        if (deleteResponse)
                            DiscordUtilities!.SendRespondMessageToInteraction(interactionId, content, embedBuider, null, true, Config.Embeds.StatsNotFound.SilentResponse);
                        else
                            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, Config.Embeds.StatsNotFound.SilentResponse);
                    });
                }
            }
            else
            {
                DiscordUtilities!.SendConsoleMessage($"Server '{server}' was not found in Stored Servers (RespondWithStatsBySteamID)", MessageType.Error);
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occured while loading Player Stats data: '{ex.Message}' (SelectedPlayerResponse)", MessageType.Error);
        }
    }

    public async Task RespondWithSearchedPlayersByName(string name, string server, int interactionId)
    {
        try
        {
            var searchedPlayers = new Dictionary<string, string?>();
            var serverData = storedServers[server];

            var sqlCommand = new StringBuilder();
            foreach (var table in serverData.Tables)
            {
                var data = table.Value;
                if (!string.IsNullOrEmpty(data.SteamIdColumn) && !string.IsNullOrEmpty(data.NameColumn))
                    sqlCommand.Append($"SELECT {data.SteamIdColumn}, {data.NameColumn}  FROM `{table.Key}` WHERE `{data.NameColumn}` LIKE '%{name}%';");
            }

            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();
                using (var command = new MySqlCommand(sqlCommand.ToString(), connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        do
                        {
                            while (await reader.ReadAsync())
                            {
                                var steamId = reader.GetString(0);
                                var playerName = reader.GetString(1);

                                if (!string.IsNullOrEmpty(steamId))
                                {
                                    searchedPlayers[steamId] = playerName;
                                }
                            }
                        }
                        while (await reader.NextResultAsync());
                    }
                }
            }

            var customVariables = new Dictionary<string, string>
            {
                { "{VALUE}", name },
                { "{SERVER}", server }
            };

            if (searchedPlayers.Count == 1)
            {
                await RespondWithStatsBySteamID(searchedPlayers.First().Key, server, interactionId, false);
            }
            else if (searchedPlayers.Count > 1)
            {
                var searchedPlayersOptions = new List<Components.InteractiveMenusOptions>();
                foreach (var player in searchedPlayers)
                {
                    var resultVariables = new Dictionary<string, string>();
                    resultVariables["{name}"] = player.Value == null ? "UNKNOWN" : player.Value;
                    resultVariables["{steam_id}"] = player.Key;
                    ;
                    var replaceVariablesBuilder = new ReplaceVariables.Builder()
                    {
                        CustomVariables = resultVariables
                    };

                    var menuOption = new Components.InteractiveMenusOptions
                    {
                        Value = player.Key,
                        Label = DiscordUtilities!.ReplaceVariables(Config.Embeds.MultipleMatches.MultipleMatchesMenu.PlayersMenuFormat, replaceVariablesBuilder),
                        Description = DiscordUtilities.ReplaceVariables(Config.Embeds.MultipleMatches.MultipleMatchesMenu.PlayersMenuDescriptionFormat, replaceVariablesBuilder)
                    };
                    searchedPlayersOptions.Add(menuOption);
                }

                var playersMenu = new List<Components.InteractiveMenusBuilder>
                    {
                        new Components.InteractiveMenusBuilder
                        {
                            CustomId = $"playerstats_{server}",
                            Placeholder = Config.Embeds.MultipleMatches.MultipleMatchesMenu.MenuName,
                            MinValues = 1,
                            MaxValues = 1,
                            Options = searchedPlayersOptions
                        }
                    };

                var componentsBuilder = new Components.Builder();
                componentsBuilder.InteractiveMenus = playersMenu;

                var searchedVariables = customVariables;
                searchedVariables.Add("{RESULTS}", searchedPlayers.Count.ToString());
                var replaceVariables = new ReplaceVariables.Builder()
                {
                    CustomVariables = searchedVariables
                };

                var MultipleMatches = Config.Embeds.MultipleMatches;
                var MultipleMatchesEmbed = DiscordUtilities!.GetEmbedBuilderFromConfig(MultipleMatches, replaceVariables);
                var MultipleMatchesContent = DiscordUtilities.ReplaceVariables(Config.Embeds.MultipleMatches.Content, replaceVariables);
                DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, MultipleMatchesContent, MultipleMatchesEmbed, componentsBuilder, Config.Embeds.MultipleMatches.SilentResponse);
            }
            else if (searchedPlayers.Count == 0)
            {
                var replaceBuilder = new ReplaceVariables.Builder()
                {
                    CustomVariables = customVariables
                };
                var config = Config.Embeds.StatsNotFound;
                var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceBuilder);
                var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsNotFound.Content, replaceBuilder);
                Server.NextFrame(() =>
                {
                    DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, Config.Embeds.StatsNotFound.SilentResponse);
                });
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occured while searching data by name: '{ex.Message}' (RespondWithSearchedPlayersByName)", MessageType.Error);
            throw new Exception(ex.Message);
        }
    }

    /*public async Task LoadDataFromDatabase(string value, string server, int interactionId)
    {
        try
        {
            var serverData = storedServers[server];
            var sqlCommand = new StringBuilder();
            foreach (var table in serverData.Tables)
            {
                var tableData = table.Value;
                string whereValue = serverData.SearchType == 0 ? tableData.SteamIdColumn : tableData.NameColumn;
                sqlCommand.Append($"SELECT * FROM `{table.Key}` WHERE `{whereValue}` LIKE '%{value}%';");
            }

            var storedData = serverData.StoredData;
            if (storedData == null || storedData.Count == 0)
            {
                throw new Exception($"LoadDataFromDatabase: Invalid Stored Data in the config file! (Server: {server})");
            }

            var customVariables = new Dictionary<string, string>
            {
                { "{VALUE}", value },
                { "{SERVER}", server }
            };

            var resultSets = new List<List<Dictionary<string, string>>>();
            using (var connection = GetConnection(serverData))
            {
                await connection.OpenAsync();
                using (var command = new MySqlCommand(sqlCommand.ToString(), connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        do
                        {
                            var results = new List<Dictionary<string, string>>();
                            while (await reader.ReadAsync())
                            {
                                var rowResult = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string columnName = reader.GetName(i);
                                    if (storedData.Contains(columnName))
                                    {
                                        var columnValue = reader.GetValue(i);
                                        rowResult[columnName] = columnValue?.ToString() ?? string.Empty;
                                    }
                                }
                                results.Add(rowResult);
                            }
                            resultSets.Add(results);
                        } while (await reader.NextResultAsync());
                    }
                }
            }

            if (resultSets.Count > 0)
            {
                var combinedResults = new List<Dictionary<string, string>>();
                int maxRows = resultSets.Max(rs => rs.Count);

                for (int i = 0; i < maxRows; i++)
                {
                    var combinedRow = new Dictionary<string, string>();
                    foreach (var resultSet in resultSets)
                    {
                        if (i < resultSet.Count)
                        {
                            foreach (var kvp in resultSet[i])
                            {
                                combinedRow[kvp.Key] = kvp.Value;
                            }
                        }
                    }
                    combinedResults.Add(combinedRow);
                }

                if (combinedResults.Count > 1)
                {
                    var searchedPlayers = new List<Components.InteractiveMenusOptions>();
                    foreach (var row in combinedResults)
                    {
                        var resultVariables = new Dictionary<string, string>();
                        foreach (var item in row)
                        {
                            if (resultVariables.ContainsKey($"{{{item.Key}}}"))
                                continue;
                            resultVariables.Add($"{{{item.Key}}}", item.Value);
                        }

                        var replaceVariablesBuilder = new ReplaceVariables.Builder()
                        {
                            CustomVariables = resultVariables
                        };

                        var menuOption = new Components.InteractiveMenusOptions
                        {
                            Value = row["steam_id"],
                            Label = DiscordUtilities!.ReplaceVariables(Config.Embeds.MultipleMatches.MultipleMatchesMenu.PlayersMenuFormat, replaceVariablesBuilder),
                            Description = DiscordUtilities.ReplaceVariables(Config.Embeds.MultipleMatches.MultipleMatchesMenu.PlayersMenuDescriptionFormat, replaceVariablesBuilder)
                        };
                        searchedPlayers.Add(menuOption);
                    }

                    var playersMenu = new List<Components.InteractiveMenusBuilder>
                    {
                        new Components.InteractiveMenusBuilder
                        {
                            CustomId = $"playerstats_{server}",
                            Placeholder = Config.Embeds.MultipleMatches.MultipleMatchesMenu.MenuName,
                            MinValues = 1,
                            MaxValues = 1,
                            Options = searchedPlayers
                        }
                    };

                    var componentsBuilder = new Components.Builder();
                    componentsBuilder.InteractiveMenus = playersMenu;

                    var searchedVariables = customVariables;
                    searchedVariables.Add("{RESULTS}", combinedResults.Count.ToString());
                    var replaceVariables = new ReplaceVariables.Builder()
                    {
                        CustomVariables = searchedVariables
                    };

                    var MultipleMatches = Config.Embeds.MultipleMatches;
                    var MultipleMatchesEmbed = DiscordUtilities!.GetEmbedBuilderFromConfig(MultipleMatches, replaceVariables);
                    var MultipleMatchesContent = DiscordUtilities.ReplaceVariables(Config.Embeds.MultipleMatches.Content, replaceVariables);
                    DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, MultipleMatchesContent, MultipleMatchesEmbed, componentsBuilder, Config.Embeds.MultipleMatches.SilentResponse);
                    return;
                }
                else
                {
                    var result = combinedResults.FirstOrDefault();
                    if (result != null && result.Count > 0)
                    {
                        foreach (var item in result)
                        {
                            if (customVariables.ContainsKey($"{{{item.Key}}}"))
                                continue;
                            customVariables.Add($"{{{item.Key}}}", item.Value);
                        }

                        var replaceVariablesBuilder = new ReplaceVariables.Builder()
                        {
                            CustomVariables = customVariables
                        };
                        var StatsFound = Config.Embeds.StatsFound;
                        var StatsFoundEmbed = DiscordUtilities!.GetEmbedBuilderFromConfig(StatsFound, replaceVariablesBuilder);
                        var StatsFoundContent = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsFound.Content, replaceVariablesBuilder);
                        Server.NextFrame(() =>
                        {
                            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, StatsFoundContent, StatsFoundEmbed, null, Config.Embeds.StatsFound.SilentResponse);
                        });
                        return;
                    }
                }
            }

            var replaceBuilder = new ReplaceVariables.Builder()
            {
                CustomVariables = customVariables
            };
            var config = Config.Embeds.StatsNotFound;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.Embeds.StatsNotFound.Content, replaceBuilder);
            Server.NextFrame(() =>
            {
                DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, Config.Embeds.StatsNotFound.SilentResponse);
            });
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occured while loading Player Stats data: '{ex.Message}' (LoadDataFromDatabase)", MessageType.Error);
            throw new Exception(ex.Message);
        }
    }*/
}