using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Games;

public class IndexModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public IndexModel(LibraryApiClient api) => this.api = api;
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public List<GameDto> Items { get; private set; } = [];
    public async Task OnGetAsync()
    {
        await TryServiceAsync(async () => Items = await api.GetAllGamesAsync(Search));
    }
}
