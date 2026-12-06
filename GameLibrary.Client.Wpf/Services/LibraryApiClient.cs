using System.Net.Http;
using GameLibrary.Client.Wpf.Models;

namespace GameLibrary.Client.Wpf.Services;

//STUDENT: HTTP transport is new work. All operation bodies in this file remain unfinished.
//Use this HttpClient to call the routes below; never reference a repository or SQL from a client.
public sealed class LibraryApiClient
{
    private readonly HttpClient http;
    public LibraryApiClient(HttpClient http) => this.http = http;

    //GET api/games?search=...
    public Task<List<GameDto>> GetGamesAsync(string? search = null)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetGamesAsync remains to be written.");
    }

    //GET api/games/{id}
    public Task<GameDto?> GetGameAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetGameAsync remains to be written.");
    }

    //POST api/games
    public Task<int> AddGameAsync(GameDto game)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: AddGameAsync remains to be written.");
    }

    //PUT api/games/{id}
    public Task<bool> UpdateGameAsync(GameDto game)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: UpdateGameAsync remains to be written.");
    }

    //DELETE api/games/{id}
    public Task<bool> DeleteGameAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: DeleteGameAsync remains to be written.");
    }

    //GET api/platforms?search=...
    public Task<List<PlatformDto>> GetPlatformsAsync(string? search = null)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetPlatformsAsync remains to be written.");
    }

    //GET api/platforms/{id}
    public Task<PlatformDto?> GetPlatformAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetPlatformAsync remains to be written.");
    }

    //POST api/platforms
    public Task<int> AddPlatformAsync(PlatformDto platform)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: AddPlatformAsync remains to be written.");
    }

    //PUT api/platforms/{id}
    public Task<bool> UpdatePlatformAsync(PlatformDto platform)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: UpdatePlatformAsync remains to be written.");
    }

    //DELETE api/platforms/{id}
    public Task<bool> DeletePlatformAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: DeletePlatformAsync remains to be written.");
    }

    //GET api/playstatuses
    public Task<List<PlayStatusDto>> GetPlayStatusesAsync()
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetPlayStatusesAsync remains to be written.");
    }

    //GET api/playstatuses/{id}
    public Task<PlayStatusDto?> GetPlayStatusAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetPlayStatusAsync remains to be written.");
    }

    //GET api/configuration
    public Task<List<ApplicationConfigurationDto>> GetConfigurationAsync()
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetConfigurationAsync remains to be written.");
    }

    //GET api/configuration/{id}
    public Task<ApplicationConfigurationDto?> GetConfigurationByIdAsync(int id)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetConfigurationByIdAsync remains to be written.");
    }

    //GET api/games/{gameId}/platforms
    public Task<List<PlatformDto>> GetPlatformsForGameAsync(int gameId)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetPlatformsForGameAsync remains to be written.");
    }

    //GET api/platforms/{platformId}/games
    public Task<List<GameDto>> GetGamesForPlatformAsync(int platformId)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: GetGamesForPlatformAsync remains to be written.");
    }

    //POST api/games/{gameId}/platforms/{platformId}
    public Task<bool> AddGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: AddGamePlatformAsync remains to be written.");
    }

    //DELETE api/games/{gameId}/platforms/{platformId}
    public Task<bool> RemoveGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Send the HTTP request and handle success, missing records, and service errors.
        throw new NotImplementedException("HTTP client: RemoveGamePlatformAsync remains to be written.");
    }
}
