using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Platforms;

public class DeleteModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public DeleteModel(LibraryApiClient api) => this.api = api;
    public PlatformDto? Item { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        bool loaded = await TryServiceAsync(async () => Item = await api.GetPlatformByIdAsync(id));
        if (loaded && Item is null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        bool deleted = false;
        if (await TryServiceAsync(async () => deleted = await api.DeletePlatformAsync(id)))
            return deleted ? RedirectToPage("./Index") : NotFound();
        await TryServiceAsync(async () => Item = await api.GetPlatformByIdAsync(id));
        return Page();
    }

}
