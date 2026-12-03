using GameLibrary.Services.Models.Data;
using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

//ADO.NET CRUD follows the repository pattern used in MP3.
public sealed class PlatformRepository
{
    private readonly DatabaseConnection database;
    public PlatformRepository(DatabaseConnection database) => this.database = database;

    public async Task<List<Platform>> GetAllAsync(string? search = null)
    {
        const string sql = "SELECT Id, Name, Manufacturer FROM dbo.Platforms WHERE (@Search IS NULL OR Name LIKE '%' + @Search + '%' OR Manufacturer LIKE '%' + @Search + '%') ORDER BY Name, Id;";
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<Platform> records = [];
        while (await reader.ReadAsync()) records.Add(ReadRecord(reader));
        return records;
    }

    public async Task<Platform?> GetByIdAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("SELECT Id, Name, Manufacturer FROM dbo.Platforms WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRecord(reader) : null;
    }

    public async Task<int> AddAsync(Platform record)
    {
        const string sql = "INSERT dbo.Platforms (Name, Manufacturer) VALUES (@Name, @Manufacturer); SELECT CAST(SCOPE_IDENTITY() AS int);";
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        AddParameters(command, record);
        await connection.OpenAsync();
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(Platform record)
    {
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("UPDATE dbo.Platforms SET Name = @Name, Manufacturer = @Manufacturer WHERE Id = @Id;", connection);
        AddParameters(command, record);
        command.Parameters.AddWithValue("@Id", record.Id);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        //STUDENT: Revisit this once GamePlatforms exists; remove its links or use cascading foreign keys.
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand("DELETE FROM dbo.Platforms WHERE Id = @Id;", connection);
        command.Parameters.AddWithValue("@Id", id);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParameters(SqlCommand command, Platform record)
    {
        command.Parameters.AddWithValue("@Name", record.Name);
        command.Parameters.AddWithValue("@Manufacturer", record.Manufacturer);
    }

    private static Platform ReadRecord(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Manufacturer = reader.GetString(2)
    };
}
