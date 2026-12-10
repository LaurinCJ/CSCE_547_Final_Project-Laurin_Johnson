using System.Windows;
using System.Windows.Controls;
using GameLibrary.Client.Wpf.Models;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf.Views;

//This view uses the same grid/editor pattern as MP2, through a service boundary.
public partial class PlatformsView : UserControl
{
    private readonly LibraryApiClient api;
    private PlatformDto? selected;

    public PlatformsView(LibraryApiClient api)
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

        var records = await api.GetAllPlatformsAsync(SearchInput.Text.Trim());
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

            var record = await api.GetPlatformByIdAsync(id);
            ClearEditor();
            RecordsGrid.ItemsSource = record is null ? new List<PlatformDto>() : new List<PlatformDto> { record };
            RecordsGrid.SelectedItem = record;
            StatusText.Text = record is null ? "Record not found." : "Record loaded.";
        });
    }

    private void RecordsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RecordsGrid.SelectedItem is not PlatformDto record) return;
        selected = record;
        EditorHeading.Text = $"Editing platform {record.Id}";
        NameInput.Text = record.Name;
        ManufacturerInput.Text = record.Manufacturer;
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        ClearEditor();

    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameInput.Text) || string.IsNullOrWhiteSpace(ManufacturerInput.Text))
        {
            ShowMessage("Enter a platform name and manufacturer.");
            return;
        }
        var record = new PlatformDto
        {
            Id = selected?.Id ?? 0,
            Name = NameInput.Text.Trim(),
            Manufacturer = ManufacturerInput.Text.Trim()
        };
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            if (selected is null)
            {
                int id = await api.AddPlatformAsync(record);
                StatusText.Text = $"Created platform {id}.";
            }
            else
            {
                if (!await api.UpdatePlatformAsync(record))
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
        if (MessageBox.Show($"Delete '{selected.Name}' and its associations?", "Confirm deletion",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            bool deleted = await api.DeletePlatformAsync(id);
            ClearEditor();
            StatusText.Text = deleted ? "Record deleted." : "Record not found.";
            await RefreshAsync();
        });
    }

    private void ClearEditor()
    {
        selected = null;
        RecordsGrid.SelectedItem = null;
        EditorHeading.Text = "New platform";
        NameInput.Clear();
        ManufacturerInput.Clear();
    }

    private static void ShowMessage(string message)
    {
        MessageBox.Show(message, "Video Game Library", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
