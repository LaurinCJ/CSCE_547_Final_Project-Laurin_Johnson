using GameLibrary.Services.Data;
using GameLibrary.Services.Models.Data;
using GameLibrary.Services.Models.Service;

namespace GameLibrary.Services.Business;

//Business layer: every data operation is exposed here; additional business rules are not required.
//Repository records stay inside the server and are converted to service DTOs for the clients.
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

    public async Task<List<GameDto>> GetAllGamesAsync(string? search = null)
    {
        var records = await games.GetAllAsync(search);
        return records.Select(ToDto).ToList();
    }

    public async Task<GameDto?> GetGameByIdAsync(int id)
    {
        var record = await games.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public Task<int> AddGameAsync(GameDto game)
    {
        return games.AddAsync(ToData(game));
    }

    public Task<bool> UpdateGameAsync(GameDto game)
    {
        return games.UpdateAsync(ToData(game));
    }

    public Task<bool> DeleteGameAsync(int id)
    {
        return games.DeleteAsync(id);
    }

    public async Task<List<PlatformDto>> GetAllPlatformsAsync(string? search = null)
    {
        var records = await platforms.GetAllAsync(search);
        return records.Select(ToDto).ToList();
    }

    public async Task<PlatformDto?> GetPlatformByIdAsync(int id)
    {
        var record = await platforms.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public Task<int> AddPlatformAsync(PlatformDto platform)
    {
        return platforms.AddAsync(ToData(platform));
    }

    public Task<bool> UpdatePlatformAsync(PlatformDto platform)
    {
        return platforms.UpdateAsync(ToData(platform));
    }

    public Task<bool> DeletePlatformAsync(int id)
    {
        return platforms.DeleteAsync(id);
    }

    public async Task<List<PlayStatusDto>> GetAllPlayStatusesAsync()
    {
        var records = await statuses.GetAllAsync();
        return records.Select(ToDto).ToList();
    }

    public async Task<PlayStatusDto?> GetPlayStatusByIdAsync(int id)
    {
        var record = await statuses.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public async Task<List<ApplicationConfigurationDto>> GetAllConfigurationAsync()
    {
        var records = await configuration.GetAllAsync();
        return records.Select(ToDto).ToList();
    }

    public async Task<ApplicationConfigurationDto?> GetConfigurationByIdAsync(int id)
    {
        var record = await configuration.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public async Task<List<PlatformDto>> GetPlatformsForGameAsync(int gameId)
    {
        var records = await associations.GetPlatformsForGameAsync(gameId);
        return records.Select(ToDto).ToList();
    }

    public async Task<List<GameDto>> GetGamesForPlatformAsync(int platformId)
    {
        var records = await associations.GetGamesForPlatformAsync(platformId);
        return records.Select(ToDto).ToList();
    }

    public Task<bool> AddGamePlatformAsync(int gameId, int platformId)
    {
        return associations.AddAsync(gameId, platformId);
    }

    public Task<bool> RemoveGamePlatformAsync(int gameId, int platformId)
    {
        return associations.RemoveAsync(gameId, platformId);
    }

    private static GameDto ToDto(Game record) => new()
    {
        Id = record.Id,
        Title = record.Title,
        ReleaseYear = record.ReleaseYear,
        PlayStatusId = record.PlayStatusId,
        Notes = record.Notes
    };

    private static Game ToData(GameDto record) => new()
    {
        Id = record.Id,
        Title = record.Title,
        ReleaseYear = record.ReleaseYear,
        PlayStatusId = record.PlayStatusId,
        Notes = record.Notes
    };

    private static PlatformDto ToDto(Platform record) => new()
    {
        Id = record.Id,
        Name = record.Name,
        Manufacturer = record.Manufacturer
    };

    private static Platform ToData(PlatformDto record) => new()
    {
        Id = record.Id,
        Name = record.Name,
        Manufacturer = record.Manufacturer
    };

    private static PlayStatusDto ToDto(PlayStatus record) => new()
    {
        Id = record.Id,
        Name = record.Name
    };

    private static ApplicationConfigurationDto ToDto(ApplicationConfiguration record) => new()
    {
        Id = record.Id,
        Key = record.Key,
        Value = record.Value
    };
}
