using System.Text;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Helpers;
using MySqlConnector;

namespace Leaderboard;

public partial class Leaderboard
{
    public async Task RespondWithTopPlayers(int interactionId, string selectedServer, string selectedTopList, bool autoMessage, bool updateMessage)
    {
        Dictionary<string, Dictionary<string, string>> topPlayers = new();
        try
        {
            if (!storedServers.TryGetValue(selectedServer, out var serverData))
            {
                DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Leaderboard Message: 'Server {selectedServer} was not found'", MessageType.Error);
                return;
            }

            if (!serverData.TopList.TryGetValue(selectedTopList, out var topListData))
            {
                DiscordUtilities!.SendConsoleMessage($"An error occurred while creating Leaderboard Message: 'Top List {selectedTopList} was not found'", MessageType.Error);
                return;
            }


            using (var connection = GetConnection(topListData))
            {
                await connection.OpenAsync();
                var playersList = await GetTopPlayersList(topListData, connection);

                foreach (var playerSteamId in playersList)
                {
                    topPlayers[playerSteamId] = new();
                    StringBuilder columns = new();
                    if (topListData.StoredDataJSON.Count > 0)
                    {
                        foreach (var data in topListData.StoredDataJSON)
                        {
                            foreach (var value in data.Value)
                            {
                                if (columns.Length > 0)
                                    columns.Append(",");
                                columns.Append($"JSON_UNQUOTE(JSON_EXTRACT(`{data.Key}`, '$.{value}')) AS JSON_{value}");
                            }
                        }
                    }
                    if (topListData.StoredData.Count > 0)
                    {
                        foreach (var data in topListData.StoredData)
                        {
                            if (columns.Length > 0)
                                columns.Append(",");
                            columns.Append(data);
                        }
                    }

                    var sqlCommand = $"SELECT {columns} FROM `{topListData.Table}` WHERE `{topListData.SteamIdColumn}` = {playerSteamId};";
                    using (var command = new MySqlCommand(sqlCommand, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            do
                            {
                                var results = new List<Dictionary<string, string>>();
                                while (await reader.ReadAsync())
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        string columnName = reader.GetName(i);
                                        columnName = $"{{{columnName}}}";
                                        var columnValue = reader.GetValue(i).ToString();
                                        if (!string.IsNullOrEmpty(columnValue) && !topPlayers[playerSteamId].ContainsKey(columnName))
                                        {
                                            topPlayers[playerSteamId][columnName] = columnValue.ToString() ?? string.Empty;
                                        }
                                    }
                                }
                            } while (await reader.NextResultAsync());
                        }
                    }
                }
            }

            var Embed = new Embeds.Builder();
            if (!string.IsNullOrEmpty(topListData.Embed.Title))
                Embed.Title = topListData.Embed.Title;
            if (!string.IsNullOrEmpty(topListData.Embed.Description))
                Embed.Description = topListData.Embed.Description;
            if (!string.IsNullOrEmpty(topListData.Embed.Thumbnail))
                Embed.ThumbnailUrl = topListData.Embed.Thumbnail;
            if (!string.IsNullOrEmpty(topListData.Embed.Image))
                Embed.ImageUrl = topListData.Embed.Image;
            if (!string.IsNullOrEmpty(topListData.Embed.HEXColor))
                Embed.Color = topListData.Embed.HEXColor;
            if (!string.IsNullOrEmpty(topListData.Embed.Footer))
                Embed.Footer = topListData.Embed.Footer;
            Embed.FooterTimestamp = topListData.Embed.FooterTimestamp;


            var sbTop5Players = new StringBuilder();
            var sbTop10Players = new StringBuilder();
            var sbTop15Players = new StringBuilder();

            int position = 0;
            foreach (var player in topPlayers)
            {
                position++;
                var playerValues = player.Value;
                playerValues.Add("{PLACE_EMOJI}", GetEmojiByPlace(position, topListData));
                playerValues.Add("{PLACE}", position.ToString());
                var replaceValuesBuilder = new ReplaceVariables.Builder()
                {
                    CustomVariables = player.Value
                };

                var NameFormat = DiscordUtilities!.ReplaceVariables(topListData.Embed.PlayersListFormat.NameFormat, replaceValuesBuilder);

                if (position <= 5)
                    sbTop5Players.Append($"{NameFormat}\n");
                else if (position > 5 && position <= 10)
                    sbTop10Players.Append($"{NameFormat}\n");
                else
                    sbTop15Players.Append(handler: $"{NameFormat}\n");
            }

            Embed.Fields.Add(
                new Embeds.FieldsData
                {
                    Title = "** **",
                    Description = sbTop5Players.ToString(),
                    Inline = true
                }
            );


            if (sbTop10Players.Length > 0)
            {
                var fieldBuilder = new Embeds.FieldsData
                {
                    Title = "** **",
                    Description = sbTop10Players.ToString(),
                    Inline = true
                };
                Embed.Fields.Add(fieldBuilder);
            }

            if (sbTop15Players.Length > 0)
            {
                var fieldBuilder = new Embeds.FieldsData
                {
                    Title = "** **",
                    Description = sbTop15Players.ToString(),
                    Inline = true
                };
                Embed.Fields.Add(fieldBuilder);
            }

            var componentsBuilder = new Components.Builder();
            if (topListData.Embed.SearchButton.Enabled)
            {
                var Buttons = new List<Components.InteractiveButtonsBuilder>
                {
                    new Components.InteractiveButtonsBuilder
                    {
                        CustomId = $"playerstatsmodal_{topListData.Embed.SearchButton.ServerName}",
                        Label = topListData.Embed.SearchButton.Text,
                        Color = (Components.ButtonColor)topListData.Embed.SearchButton.Color,
                        Emoji = topListData.Embed.SearchButton.Emoji,
                    }
                };
                componentsBuilder.InteractiveButtons = Buttons;
            }

            if (autoMessage)
            {
                if (updateMessage)
                {
                    DiscordUtilities!.UpdateMessage(ulong.Parse(topListData.AutoLeaderboardUpdate.MessageID), ulong.Parse(topListData.AutoLeaderboardUpdate.ChannelID), topListData.Embed.Content, Embed, componentsBuilder);
                }
                else
                {
                    DiscordUtilities!.SendCustomMessageToChannel($"leaderboard_{selectedServer};{selectedTopList}", ulong.Parse(topListData.AutoLeaderboardUpdate.ChannelID), topListData.Embed.Content, Embed, componentsBuilder);
                }
            }
            else
            {
                DiscordUtilities!.SendRespondMessageToInteraction(interactionId, topListData.Embed.Content, Embed, componentsBuilder, false, topListData.Embed.SilentReponse);
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while sending a leaderboard message: {ex.Message}", MessageType.Error);
        }
    }

    public async Task<List<string>> GetTopPlayersList(TopListData topListData, MySqlConnection? connection)
    {
        List<string> topPlayers = new List<string>();
        try
        {
            string column = "";
            bool isStoredValuesJson = false;
            if (topListData.StoredDataJSON.Count > 0)
            {
                foreach (var x in topListData.StoredDataJSON)
                {
                    var columns = x.Value;
                    if (!columns.Contains(topListData.SortedValue))
                        continue;
                    column = x.Key;
                    isStoredValuesJson = true;
                }
            }

            if (topListData.StoredData.Count > 0)
            {
                foreach (var columns in topListData.StoredData)
                {
                    if (!columns.Contains(topListData.SortedValue))
                        continue;
                    column = columns;
                    isStoredValuesJson = false;
                }
            }

            if (string.IsNullOrEmpty(column))
            {
                DiscordUtilities!.SendConsoleMessage($"An error occurred while loading top players: 'SortedValue Column was not found!'", MessageType.Error);
                throw new Exception("SortedValue Column was not found");
            }

            var sqlCommand = new StringBuilder();
            if (isStoredValuesJson)
            {

                sqlCommand.Append($@"
                    SELECT {topListData.SteamIdColumn}
                    FROM {topListData.Table}
                    ORDER BY CAST(JSON_EXTRACT(`{column}`, '$.{topListData.SortedValue}') AS UNSIGNED) DESC
                    LIMIT {topListData.TopSize};
                ");
            }
            else
            {
                sqlCommand.Append($@"
                    SELECT {topListData.SteamIdColumn}
                    FROM {topListData.Table}
                    ORDER BY {topListData.SortedValue} DESC
                    LIMIT {topListData.TopSize};
                ");
            }


            using (MySqlCommand? command = new MySqlCommand(sqlCommand.ToString(), connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var steamIdValue = reader[topListData.SteamIdColumn];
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
    }
}