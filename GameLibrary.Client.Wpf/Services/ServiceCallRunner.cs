using System.Net.Http;
using System.Text.Json;
using System.Windows;

namespace GameLibrary.Client.Wpf.Services;

//Adapts the MP2 error wrapper to asynchronous service calls without blocking the UI.
internal static class ServiceCallRunner
{
    public static async Task RunAsync(FrameworkElement view, Func<Task> action)
    {
        view.IsEnabled = false;
        try
        {
            await action();
        }
        catch (Exception ex) when (ex is NotImplementedException or HttpRequestException
            or TaskCanceledException or JsonException or InvalidOperationException)
        {
            MessageBox.Show(ex.Message, "Service operation could not be completed",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        finally
        {
            view.IsEnabled = true;
        }
    }
}
