using System.Windows;
using System.Windows.Controls;
using GameLibrary.Client.Wpf.Models;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf.Views;

//Association controls reuse existing records; they never create or delete main records.
public partial class AssociationsView : UserControl
{
    private readonly LibraryApiClient api;

    public AssociationsView(LibraryApiClient api)
    {
        InitializeComponent();
        this.api = api;
    }

    private async void LoadChoices_Click(object sender, RoutedEventArgs e)
    {
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            int? gameId = GameChoice.SelectedValue as int?;
            int? platformId = PlatformChoice.SelectedValue as int?;
            var games = await api.GetAllGamesAsync();
            var platforms = await api.GetAllPlatformsAsync();
            GameChoice.ItemsSource = games;
            PlatformChoice.ItemsSource = platforms;
            //Match by ID because a refresh returns new DTO instances.
            GameChoice.SelectedValue = games.Any(item => item.Id == gameId) ? gameId : games.FirstOrDefault()?.Id;
            PlatformChoice.SelectedValue = platforms.Any(item => item.Id == platformId) ? platformId : platforms.FirstOrDefault()?.Id;
            PlatformsGrid.ItemsSource = null;
            GamesGrid.ItemsSource = null;
            PlatformsHeading.Text = "Platforms for game";
            GamesHeading.Text = "Games for platform";
            StatusText.Text = $"Loaded {games.Count} games and {platforms.Count} platforms.";
        });
    }

    private async void ViewPlatforms_Click(object sender, RoutedEventArgs e)
    {
        if (GameChoice.SelectedItem is not GameDto game)
        {
            ShowMessage("Choose a game first.");
            return;
        }
        await ServiceCallRunner.RunAsync(this, () => LoadPlatformsAsync(game));
    }

    private async void ViewGames_Click(object sender, RoutedEventArgs e)
    {
        if (PlatformChoice.SelectedItem is not PlatformDto platform)
        {
            ShowMessage("Choose a platform first.");
            return;
        }
        await ServiceCallRunner.RunAsync(this, () => LoadGamesAsync(platform));
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        await ChangeAssociationAsync(add: true);
    }

    private async void Remove_Click(object sender, RoutedEventArgs e)
    {
        await ChangeAssociationAsync(add: false);
    }

    private async Task ChangeAssociationAsync(bool add)
    {
        if (GameChoice.SelectedItem is not GameDto game || PlatformChoice.SelectedItem is not PlatformDto platform)
        {
            ShowMessage("Choose both a game and a platform.");
            return;
        }
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            bool changed = add
                ? await api.AddGamePlatformAsync(game.Id, platform.Id)
                : await api.RemoveGamePlatformAsync(game.Id, platform.Id);
            StatusText.Text = add
                ? (changed ? "Association added." : "This association already exists.")
                : (changed ? "Association removed. Both main records were preserved." : "This association does not exist.");
            await LoadPlatformsAsync(game);
            await LoadGamesAsync(platform);
        });
    }

    private async Task LoadPlatformsAsync(GameDto game)
    {
        PlatformsGrid.ItemsSource = await api.GetPlatformsForGameAsync(game.Id);
        PlatformsHeading.Text = $"Platforms for {game.Title} (ID {game.Id})";
    }

    private async Task LoadGamesAsync(PlatformDto platform)
    {
        GamesGrid.ItemsSource = await api.GetGamesForPlatformAsync(platform.Id);
        GamesHeading.Text = $"Games for {platform.Name} (ID {platform.Id})";
    }

    private static void ShowMessage(string message)
    {
        MessageBox.Show(message, "Video Game Library", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
