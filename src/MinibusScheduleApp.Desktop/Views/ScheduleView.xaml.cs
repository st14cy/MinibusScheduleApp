using System.Windows.Controls;
using System.Windows;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class ScheduleView : UserControl
{
    public ScheduleView()
    {
        InitializeComponent();
    }

    private async void LoadSchedule(object sender, RoutedEventArgs e)
    {
        if (DataContext is ScheduleViewModel viewModel)
            await viewModel.LoadAsync();
    }
}
