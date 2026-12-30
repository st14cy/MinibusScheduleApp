using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class TripEditorViewModel : DataViewModel
{
    private readonly ITripService trips;
    private RouteChoice? selectedRoute;
    private string? routeNumber;
    private DirectionOption? selectedType;
    private IReadOnlyList<EditableTripStop> stops = [];

    public TripEditorViewModel(ITripService trips, DateTime date)
    {
        this.trips = trips;
        ServiceDate = date;
        Number = "1";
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
            int routeId = SelectedRoute?.Id ?? throw new ArgumentException("Выберите маршрут.");
            await trips.SaveAsync(new TripPlan(0, routeId, DateOnly.FromDateTime(serviceDate), number,
                Rows.Select(x => x.Parse()).ToArray(), DriverId ?? throw new ArgumentException("Выберите водителя.")));
            if (Saved is { } navigate)
                await navigate();
        }));
    }

    public event Func<Task>? Saved;
    public event Func<Task>? Cancelled;
    public string? Assignment => SelectedRoute is { } route
        ? $"Стоимость проезда: {route.Fare.ToString("C", EditorFormat.Culture)}" : null;
    public ICommand LoadStopsCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CloseCommand { get; }
    public IReadOnlyList<RouteChoice> Routes { get; private set; } = [];
    public IEnumerable<string> RouteNumbers => Routes.Select(x => x.Number).Distinct();
    public IReadOnlyList<DirectionOption> Types { get; } =
        [new("Прямое", Direction.Forward), new("Обратное", Direction.Reverse)];
    public IReadOnlyList<ReferenceRow> Drivers { get; private set; } = [];
    public int? DriverId { get; set; }
    public string? RouteNumber
    {
        get => routeNumber;
        set
        {
            Set(ref routeNumber, value);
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

    private void SelectRoute() =>
        SelectedRoute = Routes.SingleOrDefault(x => x.Number == RouteNumber && x.Direction == SelectedType?.Value);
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

    public Task LoadAsync() => ReadAsync(async () =>
    {
        Routes = await trips.ListRoutesAsync();
        Drivers = await trips.ListDriversAsync();
        Notify(nameof(RouteNumbers));
        Notify(nameof(Drivers));
        Status = Routes.Count == 0 ? "Сначала добавьте маршрутку с двумя направлениями." : "";
    });
}
