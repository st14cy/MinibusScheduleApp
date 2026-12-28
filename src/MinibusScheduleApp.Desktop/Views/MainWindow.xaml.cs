using System.Windows;
using System.Windows.Controls;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel viewModel;
    private readonly IFleetService fleet;
    private readonly ITripService trips;

    public MainWindow(MainWindowViewModel viewModel, IFleetService fleet, ITripService trips)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.fleet = fleet;
        this.trips = trips;
        DataContext = viewModel;
        Loaded += async (_, _) => await viewModel.Schedule.RefreshAsync();
    }

    private async void OpenReference(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { Tag: ReferenceKind kind })
            return;

        new ReferenceWindow(new ReferenceEditorViewModel(fleet, kind)) { Owner = this }.ShowDialog();
        await viewModel.Catalog.RefreshAsync();
    }

    private async void AddMinibus(object sender, RoutedEventArgs e) => await EditMinibusAsync(0);

    private async void EditMinibus(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: MinibusRow row })
            await EditMinibusAsync(row.Id);
    }

    private async Task EditMinibusAsync(int id)
    {
        var editor = new MinibusWindow(new MinibusEditorViewModel(fleet, id)) { Owner = this };
        if (editor.ShowDialog() == true)
            await viewModel.Catalog.RefreshAsync();
    }

    private async void AddTrip(object sender, RoutedEventArgs e) => await EditTripAsync(null);

    private async void EditTrip(object sender, RoutedEventArgs e)
    {
        if (viewModel.Schedule.Details is { } trip)
            await EditTripAsync(trip);
    }

    private async Task EditTripAsync(TripDetails? trip)
    {
        var date = trip?.ServiceDate.ToDateTime(TimeOnly.MinValue) ?? viewModel.Schedule.ServiceDate ?? DateTime.Today;
        var edit = new TripEditorViewModel(trips, date, trip);
        var window = new TripWindow(edit) { Owner = this };
        if (window.ShowDialog() != true)
            return;

        viewModel.Schedule.ServiceDate = edit.ServiceDate;
        await viewModel.Schedule.RefreshAsync();
        await viewModel.Schedule.OpenTripAsync(edit.SavedId);
    }
}
