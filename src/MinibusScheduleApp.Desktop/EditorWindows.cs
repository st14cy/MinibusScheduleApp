using System.Windows;

namespace MinibusScheduleApp.Desktop;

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

public partial class MinibusWindow : Window
{
    public MinibusWindow(MinibusEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.Saved += () => DialogResult = true;
        Loaded += async (_, _) => await viewModel.LoadAsync();
    }
}

public partial class TripWindow : Window
{
    public TripWindow(TripEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.Saved += () => DialogResult = true;
        Loaded += async (_, _) => await viewModel.LoadAsync();
    }
}
