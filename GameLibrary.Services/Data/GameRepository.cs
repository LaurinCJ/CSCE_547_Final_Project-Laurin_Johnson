using GameLibrary.Services.Models.Data;
using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

//ADO.NET CRUD follows the repository pattern used in MP3.
public sealed class GameRepository
{
    private readonly DatabaseConnection database;
    public GameRepository(DatabaseConnection database) => this.database = database;

    public async Task<List<Game>> GetAllAsync(string? search = null)
    {
        const string sql = "SELECT Id, Title, ReleaseYear, PlayStatusId, Notes FROM dbo.Games WHERE (@Search IS NULL OR Title LIKE '%' + @Search + '%' OR Notes LIKE '%' + @Search + '%') ORDER BY Title, Id;";
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<Game> records = [];
        while (await reader.ReadAsync()) records.Add(ReadRecord(reader));
        return records;
    }

    public async Task<Game?> GetByIdAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, Title, ReleaseYear, PlayStatusId, Notes FROM dbo.Games WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRecord(reader) : null;
    }

    public async Task<int> AddAsync(Game record)
    {
        const string sql = "INSERT dbo.Games (Title, ReleaseYear, PlayStatusId, Notes) VALUES (@Title, @ReleaseYear, @PlayStatusId, @Notes); SELECT CAST(SCOPE_IDENTITY() AS int);";
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        AddParameters(command, record);
        await connection.OpenAsync();
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(Game record)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("UPDATE dbo.Games SET Title = @Title, ReleaseYear = @ReleaseYear, PlayStatusId = @PlayStatusId, Notes = @Notes WHERE Id = @Id;", connection);
        AddParameters(command, record);
        command.Parameters.AddWithValue("@Id", record.Id);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        //STUDENT: Revisit this once GamePlatforms exists; remove its links or use cascading foreign keys.
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("DELETE FROM dbo.Games WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParameters(SqlCommand command, Game record)
    {
        command.Parameters.AddWithValue("@Title", record.Title);
        command.Parameters.AddWithValue("@ReleaseYear", record.ReleaseYear);
        command.Parameters.AddWithValue("@PlayStatusId", record.PlayStatusId);
        command.Parameters.AddWithValue("@Notes", record.Notes ?? string.Empty);
    }

    private static Game ReadRecord(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Title = reader.GetString(1),
        ReleaseYear = reader.GetInt32(2),
        PlayStatusId = reader.GetInt32(3),
        Notes = reader.GetString(4)
    };
}
