using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GameLibrary.Client.Razor.Pages;

//Keeps a failed service call on the current page with a readable message.
public abstract class ServicePageModel : PageModel
{
    protected async Task<bool> TryServiceAsync(Func<Task> action)
    {
        try { await action(); return true; }
        catch (Exception ex) when (ex is NotImplementedException or HttpRequestException
            or TaskCanceledException or JsonException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return false;
        }
    }
}
