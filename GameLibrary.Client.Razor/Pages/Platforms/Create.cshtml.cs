using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Platforms;

public class CreateModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public CreateModel(LibraryApiClient api) => this.api = api;
    [BindProperty] public PlatformDto Item { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {

            return Page();
        }

        bool saved = await TryServiceAsync(async () => { await api.AddPlatformAsync(Item); });

        if (saved) return RedirectToPage("./Index");

        return Page();
    }

}
