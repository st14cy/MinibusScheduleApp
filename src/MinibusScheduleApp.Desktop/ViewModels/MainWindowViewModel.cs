namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class MainWindowViewModel(ScheduleViewModel schedule, CatalogViewModel catalog, ReportViewModel reports)
{
    public ScheduleViewModel Schedule { get; } = schedule;
    public CatalogViewModel Catalog { get; } = catalog;
    public ReportViewModel Reports { get; } = reports;
}
