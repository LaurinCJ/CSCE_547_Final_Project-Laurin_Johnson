using System.Windows;
using System.Windows.Controls;
using GameLibrary.Client.Wpf.Models;
using GameLibrary.Client.Wpf.Services;

namespace GameLibrary.Client.Wpf.Views;

//Lookup and configuration records have retrieval controls only.
public partial class ConfigurationView : UserControl
{
    private readonly LibraryApiClient api;
    private readonly Action<string> applyTitle;

    public ConfigurationView(LibraryApiClient api, Action<string> applyTitle)
    {
        InitializeComponent();
        this.api = api;
        this.applyTitle = applyTitle;
    }

    private async void ShowAll_Click(object sender, RoutedEventArgs e)
    {
        await ServiceCallRunner.RunAsync(this, async () =>
        {
            var records = await api.GetAllConfigurationAsync();
            RecordsGrid.ItemsSource = records;
            foreach (var record in records) ApplyConfiguration(record);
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
            var record = await api.GetConfigurationByIdAsync(id);
            RecordsGrid.ItemsSource = record is null ? new List<ApplicationConfigurationDto>() : new List<ApplicationConfigurationDto> { record };
            if (record is not null) ApplyConfiguration(record);
            StatusText.Text = record is null ? "Record not found." : "Record loaded.";
        });
    }

    private void ApplyConfiguration(ApplicationConfigurationDto record)
    {
        //The database value updates the window title when the setting is retrieved.
        if (record.Key == "ApplicationTitle") applyTitle(record.Value);
    }
}
