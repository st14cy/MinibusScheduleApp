using System.Windows;
using System.Windows.Controls;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class ReferenceView : UserControl
{
    public ReferenceView() => InitializeComponent();

    private async void LoadReference(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not ReferenceEditorViewModel viewModel)
            return;

        NameColumn.Header = viewModel.NameLabel;
        CountryColumn.Visibility = viewModel.HasCountry ? Visibility.Visible : Visibility.Collapsed;
        LicenseColumn.Visibility = viewModel.HasLicense ? Visibility.Visible : Visibility.Collapsed;
        ManufacturerColumn.Visibility = viewModel.HasManufacturer ? Visibility.Visible : Visibility.Collapsed;
        await viewModel.LoadAsync();
    }
}
