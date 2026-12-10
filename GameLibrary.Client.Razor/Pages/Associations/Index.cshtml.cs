using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Associations;

//The page manages pairs through the same service boundary as the other client pages.
public class IndexModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public IndexModel(LibraryApiClient api) => this.api = api;

    [BindProperty(SupportsGet = true)] public int? GameId { get; set; }
    [BindProperty(SupportsGet = true)] public int? PlatformId { get; set; }
    [TempData] public string? Message { get; set; }

    public List<GameDto> AllGames { get; private set; } = [];
    public List<PlatformDto> AllPlatforms { get; private set; } = [];
    public List<PlatformDto> PlatformsForGame { get; private set; } = [];
    public List<GameDto> GamesForPlatform { get; private set; } = [];
    public string SelectedGameTitle => AllGames.FirstOrDefault(item => item.Id == GameId)?.Title ?? "selected game";
    public string SelectedPlatformName => AllPlatforms.FirstOrDefault(item => item.Id == PlatformId)?.Name ?? "selected platform";

    public async Task OnGetAsync()
    {
        await TryServiceAsync(LoadPageAsync);
    }

    public async Task<IActionResult> OnPostViewAsync()
    {
        await TryServiceAsync(LoadPageAsync);
        return Page();
    }

    public Task<IActionResult> OnPostAddAsync() => ChangeAssociationAsync(add: true);

    public Task<IActionResult> OnPostRemoveAsync() => ChangeAssociationAsync(add: false);

    private async Task<IActionResult> ChangeAssociationAsync(bool add)
    {
        if (!GameId.HasValue || !PlatformId.HasValue)
            ModelState.AddModelError(string.Empty, "Choose both a game and a platform.");
        if (!ModelState.IsValid)
        {
            await TryServiceAsync(LoadPageAsync);
            return Page();
        }

        bool changed = false;
        bool completed = await TryServiceAsync(async () =>
        {
            changed = add
                ? await api.AddGamePlatformAsync(GameId!.Value, PlatformId!.Value)
                : await api.RemoveGamePlatformAsync(GameId!.Value, PlatformId!.Value);
        });
        if (!completed)
        {
            await TryServiceAsync(LoadPageAsync);
            return Page();
        }

        Message = add
            ? (changed ? "Association added." : "This association already exists.")
            : (changed ? "Association removed. Both main records were preserved." : "This association does not exist.");
        //Redirect after a change so refreshing the page does not repeat the POST.
        return RedirectToPage(new { GameId, PlatformId });
    }

    private async Task LoadPageAsync()
    {
        AllGames = await api.GetAllGamesAsync();
        AllPlatforms = await api.GetAllPlatformsAsync();
        if (GameId.HasValue)
            PlatformsForGame = await api.GetPlatformsForGameAsync(GameId.Value);
        if (PlatformId.HasValue)
            GamesForPlatform = await api.GetGamesForPlatformAsync(PlatformId.Value);
    }
}
