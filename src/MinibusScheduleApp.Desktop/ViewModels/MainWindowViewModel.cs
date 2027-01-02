using System.ComponentModel;
using MinibusScheduleApp.Desktop.Services;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly Dictionary<NavigationPage, ReferenceEditorViewModel> references;
    private NavigationPage currentPage;

    public MainWindowViewModel(ScheduleViewModel schedule, CatalogViewModel catalog, ReportViewModel reports, IFleetService fleet, FileLogger logger)
    {
        Schedule = schedule;
        Catalog = catalog;
        Reports = reports;
        references = new()
        {
            [NavigationPage.Owners] = new(logger, fleet, ReferenceKind.Owner),
            [NavigationPage.Drivers] = new(logger, fleet, ReferenceKind.Driver),
            [NavigationPage.Manufacturers] = new(logger, fleet, ReferenceKind.Manufacturer),
            [NavigationPage.Models] = new(logger, fleet, ReferenceKind.Model),
            [NavigationPage.Stops] = new(logger, fleet, ReferenceKind.Stop)
        };

        Schedule.PropertyChanged += (_, e) =>
        {
            if (CurrentPage == NavigationPage.Schedule && e.PropertyName == nameof(ScheduleViewModel.Editor))
                NotifyContent();
        };
        Catalog.PropertyChanged += (_, e) =>
        {
            if (CurrentPage == NavigationPage.Minibuses && e.PropertyName == nameof(CatalogViewModel.Editor))
                NotifyContent();
        };
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ScheduleViewModel Schedule { get; }
    public CatalogViewModel Catalog { get; }
    public ReportViewModel Reports { get; }

    public NavigationPage CurrentPage
    {
        get => currentPage;
        set
        {
            if (currentPage == value)
                return;
            currentPage = value;
            if (value is >= NavigationPage.Replacement and <= NavigationPage.Delays)
                Reports.SelectedReport = value switch
                {
                    NavigationPage.Replacement => 0,
                    NavigationPage.Duration => 1,
                    NavigationPage.Revenue => 2,
                    _ => 3
                };
            PropertyChanged?.Invoke(this, new(nameof(CurrentPage)));
            NotifyContent();
        }
    }

    public object CurrentContent => CurrentPage switch
    {
        NavigationPage.Schedule => (object?)Schedule.Editor ?? Schedule,
        NavigationPage.Minibuses => (object?)Catalog.Editor ?? Catalog,
        _ => references.TryGetValue(CurrentPage, out var reference) ? reference : Reports
    };

    private void NotifyContent() => PropertyChanged?.Invoke(this, new(nameof(CurrentContent)));
}
