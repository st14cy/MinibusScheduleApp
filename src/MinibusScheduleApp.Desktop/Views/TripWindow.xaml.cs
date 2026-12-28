using System.Windows;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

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
