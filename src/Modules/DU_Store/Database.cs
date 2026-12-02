using MySqlConnector;

namespace Store;
public partial class Store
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

    public async Task SendSQLCommand(string sqlCmd)
    {
        try
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                var command = new MySqlCommand(sqlCmd, connection);
                await command.ExecuteNonQueryAsync();
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while sending SQL Command after purchase: {ex.Message}", DiscordUtilitiesAPI.Helpers.MessageType.Error);
            throw new Exception($"An error occurred while sending SQL Command after purchase: {ex.Message}");
        }
    }
}