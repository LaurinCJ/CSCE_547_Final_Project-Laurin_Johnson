using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Games;

public class EditModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public EditModel(LibraryApiClient api) => this.api = api;
    [BindProperty] public GameDto Item { get; set; } = new();
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Statuses { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        bool missing = false;
        await TryServiceAsync(async () =>
        {
            var existing = await api.GetGameByIdAsync(id);
            if (existing is null) { missing = true; return; }
            Item = existing;
            await LoadStatusesAsync();
        });
        if (missing) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item.Id = id;
        if (!ModelState.IsValid)
        {
            await TryServiceAsync(LoadStatusesAsync);
            return Page();
        }
        bool missing = false;
        bool saved = await TryServiceAsync(async () => { if (!await api.UpdateGameAsync(Item)) { missing = true; return; } });
        if (missing) return NotFound();
        if (saved) return RedirectToPage("./Index");
        await TryServiceAsync(LoadStatusesAsync);
        return Page();
    }
    private async Task LoadStatusesAsync()
    {
        Statuses = (await api.GetAllPlayStatusesAsync()).Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
        {
            Value = item.Id.ToString(), Text = item.Name
        }).ToList();
    }

}
