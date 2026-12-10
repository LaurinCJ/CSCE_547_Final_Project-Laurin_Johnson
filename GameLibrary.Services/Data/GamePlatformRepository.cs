using GameLibrary.Services.Models.Data;
using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

//The crossover table stores pairs only; main records are managed by their own repositories.
public sealed class GamePlatformRepository
{
    private readonly DatabaseConnection database;

    public GamePlatformRepository(DatabaseConnection database)
    {
        this.database = database;
    }

    public async Task<List<Platform>> GetPlatformsForGameAsync(int gameId)
    {
        const string sql = """
            SELECT p.Id, p.Name, p.Manufacturer
            FROM dbo.Platforms AS p
            INNER JOIN dbo.GamePlatforms AS gp ON gp.PlatformId = p.Id
            WHERE gp.GameId = @GameId
            ORDER BY p.Name, p.Id;
            """;

        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GameId", gameId);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<Platform> records = [];
        while (await reader.ReadAsync())
        {
            records.Add(new Platform
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Manufacturer = reader.GetString(2)
            });
        }
        return records;
    }

    public async Task<List<Game>> GetGamesForPlatformAsync(int platformId)
    {
        const string sql = """
            SELECT g.Id, g.Title, g.ReleaseYear, g.PlayStatusId, g.Notes
            FROM dbo.Games AS g
            INNER JOIN dbo.GamePlatforms AS gp ON gp.GameId = g.Id
            WHERE gp.PlatformId = @PlatformId
            ORDER BY g.Title, g.Id;
            """;

        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PlatformId", platformId);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        List<Game> records = [];
        while (await reader.ReadAsync())
        {
            records.Add(new Game
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                ReleaseYear = reader.GetInt32(2),
                PlayStatusId = reader.GetInt32(3),
                Notes = reader.GetString(4)
            });
        }
        return records;
    }

    public async Task<bool> AddAsync(int gameId, int platformId)
    {
        const string sql = """
            INSERT dbo.GamePlatforms (GameId, PlatformId)
            SELECT @GameId, @PlatformId
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.GamePlatforms
                WHERE GameId = @GameId AND PlatformId = @PlatformId
            );
            """;

        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        AddPairParameters(command, gameId, platformId);
        await connection.OpenAsync();
        try
        {
            return await command.ExecuteNonQueryAsync() > 0;
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            //The primary key also prevents duplicates if two clients insert the pair together.
            return false;
        }
    }

    public async Task<bool> RemoveAsync(int gameId, int platformId)
    {
        //Only the crossover row is deleted; neither main table is changed.
        const string sql = "DELETE FROM dbo.GamePlatforms WHERE GameId = @GameId AND PlatformId = @PlatformId;";
        await using var connection = database.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        AddPairParameters(command, gameId, platformId);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddPairParameters(SqlCommand command, int gameId, int platformId)
    {
        command.Parameters.AddWithValue("@GameId", gameId);
        command.Parameters.AddWithValue("@PlatformId", platformId);
    }
}
