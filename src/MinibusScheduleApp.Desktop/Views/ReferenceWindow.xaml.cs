using System.Windows;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class ReferenceWindow : Window
{
    public ReferenceWindow(ReferenceEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        NameColumn.Header = viewModel.NameLabel;
        CountryColumn.Visibility = viewModel.HasCountry ? Visibility.Visible : Visibility.Collapsed;
        LicenseColumn.Visibility = viewModel.HasLicense ? Visibility.Visible : Visibility.Collapsed;
        ManufacturerColumn.Visibility = viewModel.HasManufacturer ? Visibility.Visible : Visibility.Collapsed;
        Loaded += async (_, _) => await viewModel.LoadAsync();
    }
}
