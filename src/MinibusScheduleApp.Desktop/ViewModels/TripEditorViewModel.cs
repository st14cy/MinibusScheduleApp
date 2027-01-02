using MinibusScheduleApp.Desktop.Services;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class TripEditorViewModel : DataViewModel
{
    private readonly ITripService trips;
    private readonly IReadOnlyList<ScheduleItem> existingStops;
    private RouteChoice? selectedRoute;
    private int? driverId;
    private DirectionOption? selectedType;
    private IReadOnlyList<EditableTripStop> stops = [];

    public TripEditorViewModel(FileLogger logger, ITripService trips, DateTime date, TripDetails? trip = null) : base(logger)
    {
        this.trips = trips;
        IsNew = trip is null;
        ServiceDate = trip?.ServiceDate.ToDateTime(TimeOnly.MinValue) ?? date;
        Number = trip?.TripNumber.ToString() ?? "1";
        existingStops = trip?.Stops.Select(stop => new ScheduleItem(trip, stop)).ToArray() ?? [];
        Rows = existingStops.Select(item => item.Entry).ToArray();
        ExistingAssignment = trip is null ? null
            : $"Маршрут {trip.RouteNumber} · {trip.Driver} · {trip.Fare.ToString("C", EditorFormat.Culture)}";
        CloseCommand = new AsyncCommand(_ => Cancelled?.Invoke() ?? Task.CompletedTask);
        LoadStopsCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            var route = SelectedRoute ?? throw new ValidationException("Выберите тип и водителя с одной назначенной маршруткой.");
            Rows = (await trips.ListStopsAsync(route.Id)).Select(x => new EditableTripStop(x.Position, x.Name, x.StopId)).ToArray();
            Status = Rows.Count == 0 ? "У маршрута нет остановок." : "";
        }));
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            if (trip is not null)
            {
                await trips.SaveAsync(new TripPlan(trip.Id, trip.RouteId, trip.ServiceDate, trip.TripNumber,
                    existingStops.Select(item => item.ReadTimes()).ToArray()));
                if (Saved is { } returnToSchedule)
                    await returnToSchedule();
                return;
            }

            if (ServiceDate is not { } serviceDate)
                throw new ValidationException("Укажите дату рейса.");
            if (!int.TryParse(Number, out var number))
                throw new ValidationException("Введите номер рейса целым числом.");
            int routeId = SelectedRoute?.Id ?? throw new ValidationException("Выберите тип и водителя с одной назначенной маршруткой.");
            await trips.SaveAsync(new TripPlan(0, routeId, DateOnly.FromDateTime(serviceDate), number,
                Rows.Select(x => x.Parse()).ToArray(), DriverId ?? throw new ValidationException("Выберите водителя.")));
            if (Saved is { } navigate)
                await navigate();
        }));
    }

    public bool IsNew { get; }
    public bool IsExisting => !IsNew;
    public string Title => IsNew ? "Новый рейс" : $"Рейс № {Number}";
    public string? ExistingAssignment { get; }

    public event Func<Task>? Saved;
    public event Func<Task>? Cancelled;
    public string? Assignment => SelectedRoute is { } route
        ? $"Маршрут {route.Number} · Стоимость проезда: {route.Fare.ToString("C", EditorFormat.Culture)}" : null;
    public ICommand LoadStopsCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CloseCommand { get; }
    public IReadOnlyList<RouteChoice> Routes { get; private set; } = [];
    public IReadOnlyList<DirectionOption> Types { get; } =
        [new("Прямое", Direction.Forward), new("Обратное", Direction.Reverse)];
    public IReadOnlyList<ReferenceRow> Drivers { get; private set; } = [];
    public int? DriverId
    {
        get => driverId;
        set
        {
            Set(ref driverId, value);
            SelectRoute();
        }
    }
    public DirectionOption? SelectedType
    {
        get => selectedType;
        set
        {
            Set(ref selectedType, value);
            SelectRoute();
        }
    }

    private void SelectRoute()
    {
        var matches = Routes.Where(x => x.DriverId == DriverId && x.Direction == SelectedType?.Value).ToArray();
        SelectedRoute = matches.Length == 1 ? matches[0] : null;
        Status = DriverId is null || SelectedType is null ? "" : matches.Length switch
        {
            0 => "У водителя нет маршрутки для выбранного типа рейса.",
            1 => "",
            _ => "За водителем закреплено несколько маршруток. Уточните назначение в справочнике."
        };
    }
    public DateTime? ServiceDate { get; set; }
    public string Number { get; set; }
    public IReadOnlyList<EditableTripStop> Rows
    {
        get => stops;
        private set => Set(ref stops, value);
    }

    public RouteChoice? SelectedRoute
    {
        get => selectedRoute;
        private set
        {
            if (selectedRoute == value)
                return;
            Set(ref selectedRoute, value);
            Rows = [];
            Notify(nameof(Assignment));
        }
    }

    public Task LoadAsync() => IsExisting ? Task.CompletedTask : ReadAsync(async () =>
    {
        Routes = await trips.ListRoutesAsync();
        Drivers = await trips.ListDriversAsync();
        Notify(nameof(Drivers));
        Status = Routes.Count == 0 ? "Сначала добавьте маршрутку с двумя направлениями." : "";
    });
}
