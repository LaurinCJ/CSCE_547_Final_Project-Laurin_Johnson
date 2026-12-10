using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using GameLibrary.Client.Razor.Models;

namespace GameLibrary.Client.Razor.Services;

//All client data access goes through HTTP. Each response is disposed after its body is read.
public sealed class LibraryApiClient
{
    private readonly HttpClient http;

    public LibraryApiClient(HttpClient http)
    {
        this.http = http;
    }

    public async Task<List<GameDto>> GetAllGamesAsync(string? search = null)
    {
        string path = "api/games";
        if (!string.IsNullOrWhiteSpace(search))
            path += "?search=" + Uri.EscapeDataString(search);
        using var response = await http.GetAsync(path);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GameDto>>()
            ?? throw new InvalidOperationException("The service did not return a game list.");
    }

    public async Task<GameDto?> GetGameByIdAsync(int id)
    {
        using var response = await http.GetAsync($"api/games/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GameDto>()
            ?? throw new InvalidOperationException("The service did not return a game record.");
    }

    public async Task<int> AddGameAsync(GameDto game)
    {
        using var response = await http.PostAsJsonAsync("api/games", game);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task<bool> UpdateGameAsync(GameDto game)
    {
        using var response = await http.PutAsJsonAsync($"api/games/{game.Id}", game);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        //HTTP 204 has no JSON body to deserialize.
        return true;
    }

    public async Task<bool> DeleteGameAsync(int id)
    {
        using var response = await http.DeleteAsync($"api/games/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<PlatformDto>> GetAllPlatformsAsync(string? search = null)
    {
        string path = "api/platforms";
        if (!string.IsNullOrWhiteSpace(search))
            path += "?search=" + Uri.EscapeDataString(search);
        using var response = await http.GetAsync(path);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PlatformDto>>()
            ?? throw new InvalidOperationException("The service did not return a platform list.");
    }

    public async Task<PlatformDto?> GetPlatformByIdAsync(int id)
    {
        using var response = await http.GetAsync($"api/platforms/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlatformDto>()
            ?? throw new InvalidOperationException("The service did not return a platform record.");
    }

    public async Task<int> AddPlatformAsync(PlatformDto platform)
    {
        using var response = await http.PostAsJsonAsync("api/platforms", platform);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task<bool> UpdatePlatformAsync(PlatformDto platform)
    {
        using var response = await http.PutAsJsonAsync($"api/platforms/{platform.Id}", platform);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        //HTTP 204 has no JSON body to deserialize.
        return true;
    }

    public async Task<bool> DeletePlatformAsync(int id)
    {
        using var response = await http.DeleteAsync($"api/platforms/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<PlayStatusDto>> GetAllPlayStatusesAsync()
    {
        using var response = await http.GetAsync("api/playstatuses");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PlayStatusDto>>()
            ?? throw new InvalidOperationException("The service did not return the requested list.");
    }

    public async Task<PlayStatusDto?> GetPlayStatusByIdAsync(int id)
    {
        using var response = await http.GetAsync($"api/playstatuses/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlayStatusDto>()
            ?? throw new InvalidOperationException("The service did not return the requested record.");
    }

    public async Task<List<ApplicationConfigurationDto>> GetAllConfigurationAsync()
    {
        using var response = await http.GetAsync("api/configuration");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ApplicationConfigurationDto>>()
            ?? throw new InvalidOperationException("The service did not return the requested list.");
    }

    public async Task<ApplicationConfigurationDto?> GetConfigurationByIdAsync(int id)
    {
        using var response = await http.GetAsync($"api/configuration/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ApplicationConfigurationDto>()
            ?? throw new InvalidOperationException("The service did not return the requested record.");
    }

    public async Task<List<PlatformDto>> GetPlatformsForGameAsync(int gameId)
    {
        using var response = await http.GetAsync($"api/games/{gameId}/platforms");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PlatformDto>>()
            ?? throw new InvalidOperationException("The service did not return the associated platforms.");
    }

    public async Task<List<GameDto>> GetGamesForPlatformAsync(int platformId)
    {
        using var response = await http.GetAsync($"api/platforms/{platformId}/games");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GameDto>>()
            ?? throw new InvalidOperationException("The service did not return the associated games.");
    }

    public async Task<bool> AddGamePlatformAsync(int gameId, int platformId)
    {
        using var response = await http.PostAsync($"api/games/{gameId}/platforms/{platformId}", null);
        response.EnsureSuccessStatusCode();
        //The Boolean body distinguishes a new pair from one that already exists.
        return await response.Content.ReadFromJsonAsync<bool>();
    }

    public async Task<bool> RemoveGamePlatformAsync(int gameId, int platformId)
    {
        using var response = await http.DeleteAsync($"api/games/{gameId}/platforms/{platformId}");
        response.EnsureSuccessStatusCode();
        //Association deletion returns HTTP 200 with JSON, unlike main-record deletion.
        return await response.Content.ReadFromJsonAsync<bool>();
    }
}
