using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Models;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class ScheduleViewModel : DataViewModel
{
    private readonly IScheduleReader reader;
    private readonly ITripService tripService;
    private IReadOnlyList<TripRow> trips = [];
    private DateTime? serviceDate = DateTime.Today;
    private string? routeNumber;
    private DirectionOption? selectedDirection;
    private TripEditorViewModel? editor;
    private bool loaded;

    public ScheduleViewModel(IScheduleReader reader, ITripService tripService)
    {
        this.reader = reader;
        this.tripService = tripService;
        selectedDirection = Directions[0];
        RefreshCommand = new AsyncCommand(_ => RefreshAsync());
        ResetCommand = new AsyncCommand(_ => ResetAsync());
        OpenTripCommand = new AsyncCommand(row => row is ScheduleItem item ? OpenTripAsync(item.Id) : Task.CompletedTask);
        AddTripCommand = new AsyncCommand(_ => ShowEditorAsync(null));
    }

    public ICommand RefreshCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand OpenTripCommand { get; }
    public ICommand AddTripCommand { get; }
    public IReadOnlyList<DirectionOption> Directions { get; } =
        [new("Оба направления", null), new("Прямое", Direction.Forward), new("Обратное", Direction.Reverse)];

    public IReadOnlyList<string> RouteNumbers => trips.Select(item => item.RouteNumber).Distinct().Order().ToArray();

    public DateTime? ServiceDate
    {
        get => serviceDate;
        set
        {
            if (serviceDate == value)
                return;

            Set(ref serviceDate, value);
            trips = [];
            Notify(nameof(RouteNumbers));
            Notify(nameof(Rows));
            Status = value.HasValue ? "Нажмите «Показать», чтобы загрузить рейсы на эту дату." : "Выберите дату обслуживания.";
        }
    }

    public string? RouteNumber
    {
        get => routeNumber;
        set
        {
            Set(ref routeNumber, value);
            Notify(nameof(Rows));
        }
    }

    public DirectionOption? SelectedDirection
    {
        get => selectedDirection;
        set
        {
            Set(ref selectedDirection, value);
            Notify(nameof(Rows));
        }
    }

    public IReadOnlyList<ScheduleItem> Rows => trips
        .Where(item => string.IsNullOrEmpty(RouteNumber) || item.RouteNumber == RouteNumber)
        .Where(item => SelectedDirection?.Value is not { } direction || item.Direction == direction)
        .Select(item => new ScheduleItem(item))
        .ToArray();

    public TripEditorViewModel? Editor
    {
        get => editor;
        private set => Set(ref editor, value);
    }

    public Task LoadAsync() =>
        loaded ? Task.CompletedTask : LoadTripsAsync(fallbackToLatest: ServiceDate == DateTime.Today);

    public Task RefreshAsync() => LoadTripsAsync(fallbackToLatest: false);

    private Task LoadTripsAsync(bool fallbackToLatest)
    {
        if (ServiceDate is not { } date)
        {
            Status = "Выберите дату обслуживания.";
            return Task.CompletedTask;
        }

        return ReadAsync(async () =>
        {
            var requestedDate = DateOnly.FromDateTime(date);
            var result = await reader.ListTripsAsync(requestedDate, CancellationToken.None);
            DateOnly? fallbackDate = null;
            if (fallbackToLatest && result.Count == 0
                && await reader.GetLatestServiceDateAsync(CancellationToken.None) is { } latest
                && latest != requestedDate)
            {
                var latestTrips = await reader.ListTripsAsync(latest, CancellationToken.None);
                if (latestTrips.Count > 0)
                {
                    fallbackDate = latest;
                    result = latestTrips;
                }
            }

            if (ServiceDate != date)
                return;

            if (fallbackDate is { } selectedDate)
                ServiceDate = selectedDate.ToDateTime(TimeOnly.MinValue);

            trips = result;
            loaded = true;
            Notify(nameof(RouteNumbers));
            Notify(nameof(Rows));
            Status = trips.Count == 0 ? "На эту дату нет рейсов." : "";
        });
    }

    public async Task OpenTripAsync(int id)
    {
        TripDetails? details = null;
        var listStatus = Status;
        await ReadAsync(async () =>
        {
            details = await reader.GetTripAsync(id, CancellationToken.None);
            Status = details is null ? "Рейс больше не доступен." : listStatus;
        });
        if (details is not null)
            await ShowEditorAsync(details);
    }

    private async Task ShowEditorAsync(TripDetails? details)
    {
        var date = details?.ServiceDate.ToDateTime(TimeOnly.MinValue) ?? ServiceDate ?? DateTime.Today;
        var next = new TripEditorViewModel(tripService, date, details);
        next.Cancelled += async () =>
        {
            Editor = null;
            if (next.SavedId != 0)
                await RefreshAsync();
        };
        next.Saved += async () =>
        {
            if (next.ServiceDate != ServiceDate)
                ServiceDate = next.ServiceDate;
            await RefreshAsync();
            await OpenTripAsync(next.SavedId);
        };
        Editor = next;
        await next.LoadAsync();
    }

    private Task ResetAsync()
    {
        ServiceDate = DateTime.Today;
        RouteNumber = null;
        SelectedDirection = Directions[0];
        return RefreshAsync();
    }
}
