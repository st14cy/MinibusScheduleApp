using System.Windows.Controls;
using System.Windows;
using System.Windows.Input;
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

    private void EditTrip(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid && e.OriginalSource is DependencyObject source
            && ItemsControl.ContainerFromElement(grid, source) is DataGridRow { Item: ScheduleItem trip }
            && DataContext is ScheduleViewModel viewModel && viewModel.OpenTripCommand.CanExecute(trip))
            viewModel.OpenTripCommand.Execute(trip);
    }
}
