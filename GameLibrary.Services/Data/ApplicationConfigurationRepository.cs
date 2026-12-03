using GameLibrary.Services.Models.Data;
using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

//Read-only SELECT operations adapt the GetAll/GetById pattern from MP3.
public sealed class ApplicationConfigurationRepository
{
    private readonly DatabaseConnection database;
    public ApplicationConfigurationRepository(DatabaseConnection database) => this.database = database;

    public async Task<List<ApplicationConfiguration>> GetAllAsync()
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, [Key], [Value] FROM dbo.ApplicationConfiguration ORDER BY Id;", connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<ApplicationConfiguration> records = [];
        while (await reader.ReadAsync()) records.Add(ReadRecord(reader));
        return records;
    }

    public async Task<ApplicationConfiguration?> GetByIdAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, [Key], [Value] FROM dbo.ApplicationConfiguration WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRecord(reader) : null;
    }

    private static ApplicationConfiguration ReadRecord(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Key = reader.GetString(1),
        Value = reader.GetString(2)
    };
}
