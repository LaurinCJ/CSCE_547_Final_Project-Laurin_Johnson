using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using GameLibrary.Client.Razor.Models;

namespace GameLibrary.Client.Razor.Services;

//All required HTTP methods are already declared. Fill in one body at a time.
//Use http for every operation; never reference a repository or database from a client.
//Dispose response messages after reading them. Unexpected HTTP failures must not be treated as success.
public sealed class LibraryApiClient
{
    private readonly HttpClient http;

    public LibraryApiClient(HttpClient http)
    {
        this.http = http;
    }

    //GET api/games?search=...
    public async Task<List<GameDto>> GetGamesAsync(string? search = null)
    {
        //STUDENT: Send GET to api/games; append the search query when search is provided.
        //URL-encode the search text. Require a successful response and deserialize the JSON list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetGamesAsync remains to be written.");
    }

    //GET api/games/{id}
    public async Task<GameDto?> GetGameAsync(int id)
    {
        //STUDENT: Send GET to api/games/{id}.
        //Return null for HTTP 404. For other responses require success, then deserialize the DTO.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetGameAsync remains to be written.");
    }

    //POST api/games
    public async Task<int> AddGameAsync(GameDto game)
    {
        //STUDENT: Send POST to api/games, serializing game as JSON.
        //Require success and deserialize the integer ID from the HTTP 201 response body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: AddGameAsync remains to be written.");
    }

    //PUT api/games/{id}
    public async Task<bool> UpdateGameAsync(GameDto game)
    {
        //STUDENT: Send PUT to api/games/{game.Id}, serializing game as JSON.
        //Return false for HTTP 404. Otherwise require success and return true; HTTP 204 has no JSON body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: UpdateGameAsync remains to be written.");
    }

    //DELETE api/games/{id}
    public async Task<bool> DeleteGameAsync(int id)
    {
        //STUDENT: Send DELETE to api/games/{id}.
        //Return false for HTTP 404. Otherwise require success and return true; HTTP 204 has no JSON body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: DeleteGameAsync remains to be written.");
    }

    //GET api/platforms?search=...
    public async Task<List<PlatformDto>> GetPlatformsAsync(string? search = null)
    {
        //STUDENT: Send GET to api/platforms; append the search query when search is provided.
        //URL-encode the search text. Require a successful response and deserialize the JSON list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetPlatformsAsync remains to be written.");
    }

    //GET api/platforms/{id}
    public async Task<PlatformDto?> GetPlatformAsync(int id)
    {
        //STUDENT: Send GET to api/platforms/{id}.
        //Return null for HTTP 404. For other responses require success, then deserialize the DTO.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetPlatformAsync remains to be written.");
    }

    //POST api/platforms
    public async Task<int> AddPlatformAsync(PlatformDto platform)
    {
        //STUDENT: Send POST to api/platforms, serializing platform as JSON.
        //Require success and deserialize the integer ID from the HTTP 201 response body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: AddPlatformAsync remains to be written.");
    }

    //PUT api/platforms/{id}
    public async Task<bool> UpdatePlatformAsync(PlatformDto platform)
    {
        //STUDENT: Send PUT to api/platforms/{platform.Id}, serializing platform as JSON.
        //Return false for HTTP 404. Otherwise require success and return true; HTTP 204 has no JSON body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: UpdatePlatformAsync remains to be written.");
    }

    //DELETE api/platforms/{id}
    public async Task<bool> DeletePlatformAsync(int id)
    {
        //STUDENT: Send DELETE to api/platforms/{id}.
        //Return false for HTTP 404. Otherwise require success and return true; HTTP 204 has no JSON body.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: DeletePlatformAsync remains to be written.");
    }

    //GET api/playstatuses
    public async Task<List<PlayStatusDto>> GetPlayStatusesAsync()
    {
        //STUDENT: Send GET to api/playstatuses, require success, and deserialize the JSON list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetPlayStatusesAsync remains to be written.");
    }

    //GET api/playstatuses/{id}
    public async Task<PlayStatusDto?> GetPlayStatusAsync(int id)
    {
        //STUDENT: Send GET to api/playstatuses/{id}.
        //Return null for HTTP 404. Otherwise require success, then deserialize the DTO.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetPlayStatusAsync remains to be written.");
    }

    //GET api/configuration
    public async Task<List<ApplicationConfigurationDto>> GetConfigurationAsync()
    {
        //STUDENT: Send GET to api/configuration, require success, and deserialize the JSON list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetConfigurationAsync remains to be written.");
    }

    //GET api/configuration/{id}
    public async Task<ApplicationConfigurationDto?> GetConfigurationByIdAsync(int id)
    {
        //STUDENT: Send GET to api/configuration/{id}.
        //Return null for HTTP 404. Otherwise require success, then deserialize the DTO.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetConfigurationByIdAsync remains to be written.");
    }

    //GET api/games/{gameId}/platforms
    public async Task<List<PlatformDto>> GetPlatformsForGameAsync(int gameId)
    {
        //STUDENT: Send GET to api/games/{gameId}/platforms, require success, and deserialize the JSON list.
        //An empty list means the existing game has no associated platforms.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetPlatformsForGameAsync remains to be written.");
    }

    //GET api/platforms/{platformId}/games
    public async Task<List<GameDto>> GetGamesForPlatformAsync(int platformId)
    {
        //STUDENT: Send GET to api/platforms/{platformId}/games, require success, and deserialize the JSON list.
        //An empty list means the existing platform has no associated games.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: GetGamesForPlatformAsync remains to be written.");
    }

    //POST api/games/{gameId}/platforms/{platformId}
    public async Task<bool> AddGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Send POST to api/games/{gameId}/platforms/{platformId}; both IDs are in the URL.
        //Require success and deserialize the Boolean response. False means the association already exists.
        //A missing parent record is an HTTP error, not a duplicate association.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: AddGamePlatformAsync remains to be written.");
    }

    //DELETE api/games/{gameId}/platforms/{platformId}
    public async Task<bool> RemoveGamePlatformAsync(int gameId, int platformId)
    {
        //STUDENT: Send DELETE to api/games/{gameId}/platforms/{platformId}.
        //Require success and deserialize the Boolean response. False means the association did not exist.
        //Unlike main-record deletion, this endpoint returns JSON with HTTP 200.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("HTTP client: RemoveGamePlatformAsync remains to be written.");
    }
}
