using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf;

public partial class App : Application
{
    private readonly HttpClient http = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            //Read beside the executable so launching from Visual Studio or another folder works.
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var settings = JsonDocument.Parse(File.ReadAllText(path));
            string address = settings.RootElement.GetProperty("ServiceBaseUrl").GetString()
                ?? throw new InvalidOperationException("ServiceBaseUrl is missing from appsettings.json.");
            http.BaseAddress = new Uri(address);
            var api = new LibraryApiClient(http);
            MainWindow = new MainWindow(api);
            MainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Unable to start Game Library", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        http.Dispose();
        base.OnExit(e);
    }
}
