using System.Windows;
using GameLibrary.Client.Wpf.Services;
using GameLibrary.Client.Wpf.Views;

namespace GameLibrary.Client.Wpf;

//The window hosts the tabs; each view owns its own controls and event handlers.
public partial class MainWindow : Window
{
    public MainWindow(LibraryApiClient api)
    {
        InitializeComponent();
        GamesTab.Content = new GamesView(api);
        PlatformsTab.Content = new PlatformsView(api);
        AssociationsTab.Content = new AssociationsView(api);
        StatusesTab.Content = new PlayStatusesView(api);
        ConfigurationTab.Content = new ConfigurationView(api, title => Title = title);
    }
}
