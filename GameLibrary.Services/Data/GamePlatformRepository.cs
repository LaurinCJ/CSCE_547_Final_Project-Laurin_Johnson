using GameLibrary.Services.Models.Data;

namespace GameLibrary.Services.Data;

//STUDENT: This entire repository needs its many-to-many SQL implementation.
//Add returns true for a new pair and false for an existing pair; enforce uniqueness in SQL too.
//Remove returns false when the pair does not exist. Neither operation deletes a game or platform.
public sealed class GamePlatformRepository
{
    private readonly DatabaseConnection database;
    public GamePlatformRepository(DatabaseConnection database) => this.database = database;
    public Task<List<Platform>> GetPlatformsForGameAsync(int gameId)
    {
        //STUDENT: Use the two foreign keys to perform this association operation.
        throw new NotImplementedException("Association repository: GetPlatformsForGameAsync remains to be written.");
    }

    public Task<List<Game>> GetGamesForPlatformAsync(int platformId)
    {
        //STUDENT: Use the two foreign keys to perform this association operation.
        throw new NotImplementedException("Association repository: GetGamesForPlatformAsync remains to be written.");
    }

    public Task<bool> AddAsync(int gameId, int platformId)
    {
        //STUDENT: Use the two foreign keys to perform this association operation.
        throw new NotImplementedException("Association repository: AddAsync remains to be written.");
    }

    public Task<bool> RemoveAsync(int gameId, int platformId)
    {
        //STUDENT: Use the two foreign keys to perform this association operation.
        throw new NotImplementedException("Association repository: RemoveAsync remains to be written.");
    }
}
