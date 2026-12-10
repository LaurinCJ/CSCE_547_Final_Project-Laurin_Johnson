using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.PlayStatuses;

public class IndexModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public IndexModel(LibraryApiClient api) => this.api = api;
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    public List<PlayStatusDto> Items { get; private set; } = [];
    public async Task OnGetAsync()
    {
        await TryServiceAsync(async () =>
        {
            if (Id.HasValue)
            {
                var item = await api.GetPlayStatusByIdAsync(Id.Value);
                if (item is null) ModelState.AddModelError(string.Empty, "Record not found.");
                else Items.Add(item);
            }
            else Items = await api.GetAllPlayStatusesAsync();
        });
    }
}
