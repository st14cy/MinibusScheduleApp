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

    private void EditSelectedStop(object sender, RoutedEventArgs e)
    {
        if (Records.SelectedItem is not ScheduleItem selected)
            return;
        if (Records.CurrentColumn is null || Records.CurrentColumn.IsReadOnly)
            Records.CurrentCell = new DataGridCellInfo(selected, PlannedColumn);
        Records.Focus();
        Records.BeginEdit();
    }
}
