using System.Windows;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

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
