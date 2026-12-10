using System.Windows;
using System.Windows.Controls;
using GameLibrary.Client.Wpf.Models;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf.Views;

//This view uses the same grid/editor pattern as MP2, through a service boundary.
public partial class GamesView : UserControl
{
    private readonly LibraryApiClient api;
    private GameDto? selected;

    public GamesView(LibraryApiClient api)
    {
        InitializeComponent();
        this.api = api;
    }

    private async void ShowAll_Click(object sender, RoutedEventArgs e)
    {
        SearchInput.Clear();
        await ServiceCallRunner.RunAsync(this, RefreshAsync);
    }

    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        await ServiceCallRunner.RunAsync(this, RefreshAsync);
    }

    private async Task RefreshAsync()
    {
        await LoadStatusesAsync();
        var records = await api.GetAllGamesAsync(SearchInput.Text.Trim());
        ClearEditor();
        RecordsGrid.ItemsSource = records;
        StatusText.Text = $"Records shown: {records.Count}";
    }

    private async void GetById_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(RecordIdInput.Text, out int id))
        {
            ShowMessage("Enter a whole-number record ID.");
            return;
        }
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            await LoadStatusesAsync();
            var record = await api.GetGameByIdAsync(id);
            ClearEditor();
            RecordsGrid.ItemsSource = record is null ? new List<GameDto>() : new List<GameDto> { record };
            RecordsGrid.SelectedItem = record;
            StatusText.Text = record is null ? "Record not found." : "Record loaded.";
        });
    }

    private void RecordsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RecordsGrid.SelectedItem is not GameDto record) return;
        selected = record;
        EditorHeading.Text = $"Editing game {record.Id}";
        TitleInput.Text = record.Title;
        YearInput.Text = record.ReleaseYear.ToString();
        StatusInput.SelectedValue = record.PlayStatusId;
        NotesInput.Text = record.Notes ?? string.Empty;
    }

    private async void New_Click(object sender, RoutedEventArgs e)
    {
        ClearEditor();
        await ServiceCallRunner.RunAsync(this, LoadStatusesAsync);
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleInput.Text))
        {
            ShowMessage("Enter a game title.");
            return;
        }
        if (!int.TryParse(YearInput.Text, out int year))
        {
            ShowMessage("Enter a whole-number release year.");
            return;
        }
        if (StatusInput.SelectedValue is not int statusId)
        {
            ShowMessage("Choose a play status. Use Show all or New / clear to load the list.");
            return;
        }
        var record = new GameDto
        {
            Id = selected?.Id ?? 0,
            Title = TitleInput.Text.Trim(),
            ReleaseYear = year,
            PlayStatusId = statusId,
            Notes = NotesInput.Text.Trim()
        };
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            if (selected is null)
            {
                int id = await api.AddGameAsync(record);
                StatusText.Text = $"Created game {id}.";
            }
            else
            {
                if (!await api.UpdateGameAsync(record))
                {
                    ShowMessage("This record no longer exists. Reload the list.");
                    return;
                }
                StatusText.Text = "Record updated.";
            }
            //Clear the editor after saving, even if the following list refresh fails.
            ClearEditor();
            await RefreshAsync();
        });
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null)
        {
            ShowMessage("Select a record to delete.");
            return;
        }
        int id = selected.Id;
        if (MessageBox.Show($"Delete '{selected.Title}' and its associations?", "Confirm deletion",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            bool deleted = await api.DeleteGameAsync(id);
            ClearEditor();
            StatusText.Text = deleted ? "Record deleted." : "Record not found.";
            await RefreshAsync();
        });
    }

    private void ClearEditor()
    {
        selected = null;
        RecordsGrid.SelectedItem = null;
        EditorHeading.Text = "New game";
        TitleInput.Clear();
        YearInput.Clear();
        StatusInput.SelectedIndex = -1;
        NotesInput.Clear();
    }

    private async Task LoadStatusesAsync()
    {
        //Keep the current selection when refreshing the lookup list.
        object? statusId = StatusInput.SelectedValue;
        StatusInput.ItemsSource = await api.GetAllPlayStatusesAsync();
        StatusInput.SelectedValue = statusId;
    }

    private static void ShowMessage(string message)
    {
        MessageBox.Show(message, "Video Game Library", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
