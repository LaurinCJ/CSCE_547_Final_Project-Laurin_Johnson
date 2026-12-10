using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Platforms;

public class EditModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public EditModel(LibraryApiClient api) => this.api = api;
    [BindProperty] public PlatformDto Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        bool missing = false;
        await TryServiceAsync(async () =>
        {
            var existing = await api.GetPlatformByIdAsync(id);
            if (existing is null) { missing = true; return; }
            Item = existing;
        });
        if (missing) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item.Id = id;
        if (!ModelState.IsValid)
        {

            return Page();
        }
        bool missing = false;
        bool saved = await TryServiceAsync(async () => { if (!await api.UpdatePlatformAsync(Item)) { missing = true; return; } });
        if (missing) return NotFound();
        if (saved) return RedirectToPage("./Index");

        return Page();
    }

}
