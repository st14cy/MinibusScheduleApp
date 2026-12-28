using System.Windows.Controls;
using System.Windows;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class CatalogView : UserControl
{
    public CatalogView()
    {
        InitializeComponent();
    }

    private async void LoadCatalog(object sender, RoutedEventArgs e)
    {
        if (DataContext is CatalogViewModel viewModel)
            await viewModel.RefreshAsync();
    }
}
