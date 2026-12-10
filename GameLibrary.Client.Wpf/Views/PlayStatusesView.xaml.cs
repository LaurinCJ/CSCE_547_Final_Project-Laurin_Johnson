using System.Windows;
using System.Windows.Controls;
using GameLibrary.Client.Wpf.Models;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf.Views;

//Lookup and configuration records have retrieval controls only.
public partial class PlayStatusesView : UserControl
{
    private readonly LibraryApiClient api;


    public PlayStatusesView(LibraryApiClient api)
    {
        InitializeComponent();
        this.api = api;

    }

    private async void ShowAll_Click(object sender, RoutedEventArgs e)
    {
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            var records = await api.GetAllPlayStatusesAsync();
            RecordsGrid.ItemsSource = records;

            StatusText.Text = $"Records shown: {records.Count}";
        });
    }

    private async void GetById_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(RecordIdInput.Text, out int id))
        {
            MessageBox.Show("Enter a whole-number record ID.", "Video Game Library");
            return;
        }
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            var record = await api.GetPlayStatusByIdAsync(id);
            RecordsGrid.ItemsSource = record is null ? new List<PlayStatusDto>() : new List<PlayStatusDto> { record };

            StatusText.Text = record is null ? "Record not found." : "Record loaded.";
        });
    }
}
