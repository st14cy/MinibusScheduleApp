using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class TripEditorViewModel : DataViewModel
{
    private readonly ITripService trips;
    private readonly TripDetails? existing;
    private RouteChoice? selectedRoute;
    private IReadOnlyList<EditableTripStop> stops = [];
    private int selectedMode;

    public TripEditorViewModel(ITripService trips, DateTime date, TripDetails? existing)
    {
        this.trips = trips;
        this.existing = existing;
        ServiceDate = date;
        Number = existing?.TripNumber.ToString() ?? "1";
        CloseCommand = new AsyncCommand(_ => Cancelled?.Invoke() ?? Task.CompletedTask);
        LoadStopsCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            var route = SelectedRoute ?? throw new ArgumentException("Выберите маршрут и направление.");
            Rows = (await trips.ListStopsAsync(route.Id)).Select(x => new EditableTripStop(x.Position, x.Name, x.StopId)).ToArray();
            Status = Rows.Count == 0 ? "У маршрута нет остановок." : "";
        }));
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            if (ServiceDate is not { } serviceDate)
                throw new ArgumentException("Укажите дату рейса.");
            if (!int.TryParse(Number, out var number))
                throw new ArgumentException("Введите номер рейса целым числом.");
            int routeId = existing?.RouteId ?? SelectedRoute?.Id ?? throw new ArgumentException("Выберите маршрут.");
            var planMode = IsPlanMode;
            var times = Rows.Select(x => x.Parse(planMode)).ToArray();
            SavedId = await trips.SaveAsync(new TripPlan(existing?.Id ?? 0, routeId,
                DateOnly.FromDateTime(serviceDate), number, times));
            for (var index = 0; index < times.Length; index++)
                Rows[index].SavedTimes = times[index];
            if (IsNew && Saved is { } navigate)
                await navigate();
            else
                Status = planMode ? "План сохранён." : "Факт сохранён.";
        }));
    }

    public event Func<Task>? Saved;
    public event Func<Task>? Cancelled;
    public int SavedId { get; private set; }
    public bool IsNew => existing is null;
    public bool IsExisting => !IsNew;
    public string Title => IsNew ? "Новый рейс" : $"Маршрут {existing!.RouteNumber} · Рейс № {existing.TripNumber}";
    public string? Assignment => existing is { } trip
        ? $"{trip.Driver} · {trip.Fare.ToString("C", EditorFormat.Culture)}"
        : SelectedRoute is { } route ? $"{route.Driver} · {route.Fare.ToString("C", EditorFormat.Culture)}" : null;
    public ICommand LoadStopsCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CloseCommand { get; }
    public IReadOnlyList<RouteChoice> Routes { get; private set; } = [];
    public DateTime? ServiceDate { get; set; }
    public string Number { get; set; }
    public string Breadcrumb => existing is { } trip
        ? $"Расписание / {trip.ServiceDate:dd.MM.yyyy} / Рейс № {trip.TripNumber}"
        : "Расписание / Планирование";
    public string? Vehicle => existing?.MinibusNumber;
    public string? TripType => existing is { } trip
        ? trip.Direction == Models.Direction.Forward ? "Прямое" : "Обратное"
        : null;
    public bool IsPlanMode => IsNew || SelectedMode == 1;
    public bool IsFactMode => !IsPlanMode;
    public string SaveLabel => IsPlanMode ? "Сохранить план" : "Сохранить факт";
    public string BackLabel => IsNew ? "Отмена" : "К расписанию";

    public int SelectedMode
    {
        get => selectedMode;
        set
        {
            Set(ref selectedMode, value);
            Notify(nameof(IsPlanMode));
            Notify(nameof(IsFactMode));
            Notify(nameof(SaveLabel));
        }
    }

    public IReadOnlyList<EditableTripStop> Rows
    {
        get => stops;
        private set => Set(ref stops, value);
    }

    public RouteChoice? SelectedRoute
    {
        get => selectedRoute;
        set
        {
            if (selectedRoute == value)
                return;
            Set(ref selectedRoute, value);
            if (IsNew)
                Rows = [];
            Notify(nameof(Assignment));
        }
    }

    public Task LoadAsync() => ReadAsync(async () =>
    {
        if (existing is { } trip)
        {
            Rows = trip.Stops.Select(x => new EditableTripStop(x.Position, x.Stop)
            {
                Planned = EditorFormat.DateTimeText(x.PlannedArrival),
                Actual = EditorFormat.DateTimeText(x.ActualArrival),
                Boarded = x.BoardedPassengers?.ToString() ?? "",
                SavedTimes = new StopTimes(x.Position, x.PlannedArrival, x.ActualArrival, x.BoardedPassengers)
            }).ToArray();
            Status = "";
            return;
        }
        Routes = await trips.ListRoutesAsync();
        Notify(nameof(Routes));
        Status = Routes.Count == 0 ? "Сначала добавьте маршрутку с двумя направлениями." : "";
    });
}
