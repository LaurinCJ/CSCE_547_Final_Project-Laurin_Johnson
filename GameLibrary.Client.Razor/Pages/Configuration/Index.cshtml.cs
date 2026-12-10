using GameLibrary.Client.Razor.Models;
using GameLibrary.Client.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Client.Razor.Pages.Configuration;

public class IndexModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public IndexModel(LibraryApiClient api) => this.api = api;
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    public List<ApplicationConfigurationDto> Items { get; private set; } = [];
    public async Task OnGetAsync()
    {
        await TryServiceAsync(async () =>
        {
            if (Id.HasValue)
            {
                var item = await api.GetConfigurationByIdAsync(Id.Value);
                if (item is null) ModelState.AddModelError(string.Empty, "Record not found.");
                else Items.Add(item);
            }
            else Items = await api.GetAllConfigurationAsync();
        });
    }
}
