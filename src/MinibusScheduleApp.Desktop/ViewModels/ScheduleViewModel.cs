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
    private IReadOnlyList<ScheduleItem> stops = [];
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
        SaveCommand = new AsyncCommand(_ => SaveAsync());
        AddTripCommand = new AsyncCommand(_ => ShowEditorAsync());
        DeleteCommand = new AsyncCommand(row => row is ScheduleItem item ? ReadAsync(async () =>
        {
            await tripService.DeleteAsync(item.Trip.Id);
            stops = stops.Where(x => x.Trip.Id != item.Trip.Id).ToArray();
            Notify(nameof(RouteNumbers));
            Notify(nameof(Rows));
            Status = "Рейс удалён.";
        }) : Task.CompletedTask);
    }

    public ICommand RefreshCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand AddTripCommand { get; }
    public ICommand DeleteCommand { get; }
    public IReadOnlyList<DirectionOption> Directions { get; } =
        [new("Оба направления", null), new("Прямое", Direction.Forward), new("Обратное", Direction.Reverse)];

    public IReadOnlyList<string> RouteNumbers => stops.Select(item => item.Trip.RouteNumber).Distinct().Order().ToArray();

    public DateTime? ServiceDate
    {
        get => serviceDate;
        set
        {
            if (serviceDate == value)
                return;

            Set(ref serviceDate, value);
            stops = [];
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

    public IReadOnlyList<ScheduleItem> Rows => stops
        .Where(item => string.IsNullOrEmpty(RouteNumber) || item.Trip.RouteNumber == RouteNumber)
        .Where(item => SelectedDirection?.Value is not { } direction || item.Trip.Direction == direction)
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
            var result = await reader.ListTripDetailsAsync(requestedDate, CancellationToken.None);
            DateOnly? fallbackDate = null;
            if (fallbackToLatest && result.Count == 0
                && await reader.GetLatestServiceDateAsync(CancellationToken.None) is { } latest
                && latest != requestedDate)
            {
                var latestTrips = await reader.ListTripDetailsAsync(latest, CancellationToken.None);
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

            stops = result.SelectMany(trip => trip.Stops.Select(stop => new ScheduleItem(trip, stop))).ToArray();
            loaded = true;
            Notify(nameof(RouteNumbers));
            Notify(nameof(Rows));
            Status = stops.Count == 0 ? "На эту дату нет рейсов." : "";
        });
    }

    private async Task SaveAsync()
    {
        var saved = false;
        await ReadAsync(async () =>
        {
            var plans = stops.GroupBy(row => row.Trip.Id)
                .Where(group => group.Any(row => row.Changed))
                .Select(group =>
                {
                    var trip = group.First().Trip;
                    return new TripPlan(trip.Id, trip.RouteId, trip.ServiceDate, trip.TripNumber,
                        group.Select(row => row.ReadTimes()).ToArray());
                }).ToArray();
            if (plans.Length == 0)
            {
                Status = "Нет изменений для сохранения.";
                return;
            }
            foreach (var plan in plans)
                await tripService.SaveAsync(plan);
            saved = true;
        });
        if (saved)
        {
            await RefreshAsync();
            if (Status.Length == 0)
                Status = "Изменения сохранены.";
        }
    }

    private async Task ShowEditorAsync()
    {
        var next = new TripEditorViewModel(tripService, ServiceDate ?? DateTime.Today);
        next.Cancelled += () =>
        {
            Editor = null;
            return Task.CompletedTask;
        };
        next.Saved += async () =>
        {
            if (next.ServiceDate != ServiceDate)
                ServiceDate = next.ServiceDate;
            await RefreshAsync();
            Editor = null;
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
