using GameLibrary.Services.Models.Data;
using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

//Read-only SELECT operations adapt the GetAll/GetById pattern from MP3.
public sealed class PlayStatusRepository
{
    private readonly DatabaseConnection database;
    public PlayStatusRepository(DatabaseConnection database) => this.database = database;

    public async Task<List<PlayStatus>> GetAllAsync()
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, Name FROM dbo.PlayStatuses ORDER BY Id;", connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<PlayStatus> records = [];
        while (await reader.ReadAsync()) records.Add(ReadRecord(reader));
        return records;
    }

    public async Task<PlayStatus?> GetByIdAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, Name FROM dbo.PlayStatuses WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRecord(reader) : null;
    }

    private static PlayStatus ReadRecord(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1)
    };
}
