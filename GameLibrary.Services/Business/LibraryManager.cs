using GameLibrary.Services.Data;
using GameLibrary.Services.Models.Service;

namespace GameLibrary.Services.Business;

//Business layer: every data operation is exposed here; additional business rules are not required.
//STUDENT: Implement the forwarding methods and map database records to/from service DTOs.
public sealed class LibraryManager
{
    private readonly GameRepository games;
    private readonly PlatformRepository platforms;
    private readonly PlayStatusRepository statuses;
    private readonly ApplicationConfigurationRepository configuration;
    private readonly GamePlatformRepository associations;

    public LibraryManager(GameRepository games, PlatformRepository platforms,
        PlayStatusRepository statuses, ApplicationConfigurationRepository configuration,
        GamePlatformRepository associations)
    {
        this.games = games;
        this.platforms = platforms;
        this.statuses = statuses;
        this.configuration = configuration;
        this.associations = associations;
    }

    public Task<List<GameDto>> GetGamesAsync(string? search = null)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetGamesAsync remains to be written.");
    }

    public Task<GameDto?> GetGameAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetGameAsync remains to be written.");
    }

    public Task<int> AddGameAsync(GameDto game)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: AddGameAsync remains to be written.");
    }

    public Task<bool> UpdateGameAsync(GameDto game)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: UpdateGameAsync remains to be written.");
    }

    public Task<bool> DeleteGameAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: DeleteGameAsync remains to be written.");
    }

    public Task<List<PlatformDto>> GetPlatformsAsync(string? search = null)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetPlatformsAsync remains to be written.");
    }

    public Task<PlatformDto?> GetPlatformAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetPlatformAsync remains to be written.");
    }

    public Task<int> AddPlatformAsync(PlatformDto platform)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: AddPlatformAsync remains to be written.");
    }

    public Task<bool> UpdatePlatformAsync(PlatformDto platform)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: UpdatePlatformAsync remains to be written.");
    }

    public Task<bool> DeletePlatformAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: DeletePlatformAsync remains to be written.");
    }

    public Task<List<PlayStatusDto>> GetPlayStatusesAsync()
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetPlayStatusesAsync remains to be written.");
    }

    public Task<PlayStatusDto?> GetPlayStatusAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetPlayStatusAsync remains to be written.");
    }

    public Task<List<ApplicationConfigurationDto>> GetConfigurationAsync()
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetConfigurationAsync remains to be written.");
    }

    public Task<ApplicationConfigurationDto?> GetConfigurationByIdAsync(int id)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetConfigurationByIdAsync remains to be written.");
    }

    public Task<List<PlatformDto>> GetPlatformsForGameAsync(int gameId)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetPlatformsForGameAsync remains to be written.");
    }

    public Task<List<GameDto>> GetGamesForPlatformAsync(int platformId)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: GetGamesForPlatformAsync remains to be written.");
    }

    public Task<bool> AddGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: AddGamePlatformAsync remains to be written.");
    }

    public Task<bool> RemoveGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Call the matching repository operation and convert models where needed.
        throw new NotImplementedException("Business layer: RemoveGamePlatformAsync remains to be written.");
    }
}
