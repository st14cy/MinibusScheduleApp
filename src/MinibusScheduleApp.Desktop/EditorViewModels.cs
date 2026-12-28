using System.Globalization;
using System.Windows.Input;
using MinibusScheduleApp.Desktop.Data;

namespace MinibusScheduleApp.Desktop;

public sealed class ReferenceEditorViewModel : DataViewModel
{
    private readonly FleetService fleet;
    private readonly ReferenceKind kind;
    private IReadOnlyList<ReferenceRow> rows = [];
    private ReferenceRow? selected;

    public ReferenceEditorViewModel(FleetService fleet, ReferenceKind kind)
    {
        this.fleet = fleet;
        this.kind = kind;
        NewCommand = new AsyncCommand(_ =>
        {
            Selected = null;
            return Task.CompletedTask;
        });
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            await fleet.SaveReferenceAsync(kind, new(
                Selected?.Id ?? 0, Name, Country,
                LicenseDate is { } date ? DateOnly.FromDateTime(date) : null, ManufacturerId));
            await LoadRowsAsync();
            Selected = null;
            Status = "Запись сохранена.";
        }));
    }

    public string Title => kind switch
    {
        ReferenceKind.Owner => "Владельцы",
        ReferenceKind.Driver => "Водители",
        ReferenceKind.Manufacturer => "Производители",
        ReferenceKind.Model => "Марки",
        ReferenceKind.Stop => "Остановки",
        _ => ""
    };

    public string NameLabel => kind is ReferenceKind.Owner or ReferenceKind.Driver ? "ФИО" : "Название";
    public bool HasCountry => kind == ReferenceKind.Manufacturer;
    public bool HasLicense => kind == ReferenceKind.Driver;
    public bool HasManufacturer => kind == ReferenceKind.Model;
    public IReadOnlyList<ReferenceRow> Manufacturers { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Rows => rows;
    public ICommand NewCommand { get; }
    public ICommand SaveCommand { get; }

    public ReferenceRow? Selected
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            Name = value?.Name ?? "";
            Country = value?.Country ?? "";
            LicenseDate = value?.LicenseDate?.ToDateTime(TimeOnly.MinValue);
            ManufacturerId = value?.ManufacturerId;
            Notify(nameof(Name));
            Notify(nameof(Country));
            Notify(nameof(LicenseDate));
            Notify(nameof(ManufacturerId));
        }
    }

    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public DateTime? LicenseDate { get; set; }
    public int? ManufacturerId { get; set; }

    public Task LoadAsync() => ReadAsync(async () =>
    {
        if (HasManufacturer)
        {
            Manufacturers = await fleet.ListAsync(ReferenceKind.Manufacturer);
            Notify(nameof(Manufacturers));
        }
        await LoadRowsAsync();
        Status = rows.Count == 0 ? "Добавьте первую запись." : "";
    });

    private async Task LoadRowsAsync()
    {
        rows = await fleet.ListAsync(kind);
        Notify(nameof(Rows));
    }
}

public sealed class MinibusEditorViewModel : DataViewModel
{
    private readonly FleetService fleet;
    private readonly int id;

    public MinibusEditorViewModel(FleetService fleet, int id)
    {
        this.fleet = fleet;
        this.id = id;
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            var productionDate = ProductionDate is { } date ? DateOnly.FromDateTime(date) : (DateOnly?)null;
            if (string.IsNullOrWhiteSpace(ProductionYear) && productionDate is { } knownDate)
                ProductionYear = knownDate.Year.ToString();
            if (!int.TryParse(ProductionYear, out var year))
                throw new ArgumentException("Введите год выпуска целым числом.");
            if (!decimal.TryParse(Fare, NumberStyles.AllowDecimalPoint, EditorFormat.Culture, out var fare))
                throw new ArgumentException("Введите тариф в рублях, например 60 или 60,50.");

            await fleet.SaveMinibusAsync(new MinibusCard(id, Number, RouteNumber, OwnerId ?? 0, DriverId ?? 0, ModelId ?? 0,
                year, productionDate, fare,
                Directions.Select(x => x.Forward ?? 0).ToArray(), Directions.Select(x => x.Reverse ?? 0).ToArray()));
            Saved?.Invoke();
        }));
    }

    public event Action? Saved;
    public ICommand SaveCommand { get; }
    public string Title => id == 0 ? "Новая маршрутка" : "Карточка маршрутки";
    public IReadOnlyList<ReferenceRow> Owners { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Drivers { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Models { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Stops { get; private set; } = [];
    public IReadOnlyList<DirectionStop> Directions { get; private set; } = [];
    public string Number { get; set; } = "";
    public string RouteNumber { get; set; } = "";
    public int? OwnerId { get; set; }
    public int? DriverId { get; set; }
    public int? ModelId { get; set; }
    public string ProductionYear { get; set; } = "";
    public DateTime? ProductionDate { get; set; }
    public string Fare { get; set; } = "";

    public Task LoadAsync() => ReadAsync(async () =>
    {
        Owners = await fleet.ListAsync(ReferenceKind.Owner);
        Drivers = await fleet.ListAsync(ReferenceKind.Driver);
        Models = await fleet.ListAsync(ReferenceKind.Model);
        Stops = await fleet.ListAsync(ReferenceKind.Stop);
        Notify(nameof(Owners));
        Notify(nameof(Drivers));
        Notify(nameof(Models));
        Notify(nameof(Stops));

        MinibusCard? card = id == 0 ? null : await fleet.GetMinibusAsync(id);
        if (card is not null)
        {
            Number = card.Number;
            RouteNumber = card.RouteNumber;
            OwnerId = card.OwnerId;
            DriverId = card.DriverId;
            ModelId = card.ModelId;
            ProductionYear = card.ProductionYear.ToString();
            ProductionDate = card.ProductionDate?.ToDateTime(TimeOnly.MinValue);
            Fare = card.Fare.ToString("0.##", EditorFormat.Culture);
            foreach (var field in new[] { nameof(Number), nameof(RouteNumber), nameof(OwnerId), nameof(DriverId),
                         nameof(ModelId), nameof(ProductionYear), nameof(ProductionDate), nameof(Fare) })
                Notify(field);
        }
        Directions = Enumerable.Range(1, 10).Select(position => new DirectionStop(position)
        {
            Forward = card?.ForwardStops[position - 1],
            Reverse = card?.ReverseStops[position - 1]
        }).ToArray();
        Notify(nameof(Directions));
        Status = Owners.Count == 0 || Drivers.Count == 0 || Models.Count == 0 || Stops.Count == 0
            ? "Сначала заполните справочники владельцев, водителей, марок и остановок."
            : "";
    });
}

public sealed record DirectionStop(int Position)
{
    public int? Forward { get; set; }
    public int? Reverse { get; set; }
}

public sealed class TripEditorViewModel : DataViewModel
{
    private readonly TripService trips;
    private readonly TripDetails? existing;
    private RouteChoice? selectedRoute;
    private IReadOnlyList<EditableTripStop> stops = [];

    public TripEditorViewModel(TripService trips, DateTime date, TripDetails? existing)
    {
        this.trips = trips;
        this.existing = existing;
        ServiceDate = date;
        Number = existing?.TripNumber.ToString() ?? "1";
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
            SavedId = await trips.SaveAsync(new TripPlan(existing?.Id ?? 0, routeId,
                DateOnly.FromDateTime(serviceDate), number, Rows.Select(x => x.Parse()).ToArray()));
            Saved?.Invoke();
        }));
    }

    public event Action? Saved;
    public int SavedId { get; private set; }
    public bool IsNew => existing is null;
    public string Title => IsNew ? "Новый рейс" : $"Маршрут {existing!.RouteNumber} · Рейс № {existing.TripNumber}";
    public string? Assignment => existing is { } trip
        ? $"{trip.Driver} · {trip.Fare.ToString("C", EditorFormat.Culture)}"
        : SelectedRoute is { } route ? $"{route.Driver} · {route.Fare.ToString("C", EditorFormat.Culture)}" : null;
    public ICommand LoadStopsCommand { get; }
    public ICommand SaveCommand { get; }
    public IReadOnlyList<RouteChoice> Routes { get; private set; } = [];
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
                Boarded = x.BoardedPassengers?.ToString() ?? ""
            }).ToArray();
            Status = "";
            return;
        }
        Routes = await trips.ListRoutesAsync();
        Notify(nameof(Routes));
        Status = Routes.Count == 0 ? "Сначала добавьте маршрутку с двумя направлениями." : "";
    });
}

public sealed record EditableTripStop(short Position, string Stop, int? StopId = null)
{
    public string Planned { get; set; } = "";
    public string Actual { get; set; } = "";
    public string Boarded { get; set; } = "";

    public StopTimes Parse()
    {
        if (!EditorFormat.TryDateTime(Planned, out var planned))
            throw new ArgumentException($"Остановка {Position}: введите план в формате ДД.ММ.ГГГГ ЧЧ:ММ.");
        DateTime? actual = null;
        if (!string.IsNullOrWhiteSpace(Actual))
        {
            if (!EditorFormat.TryDateTime(Actual, out var time))
                throw new ArgumentException($"Остановка {Position}: проверьте дату и время фактического прибытия.");
            actual = time;
        }
        int? boarded = null;
        if (!string.IsNullOrWhiteSpace(Boarded))
        {
            if (!int.TryParse(Boarded, out var count) || count < 0)
                throw new ArgumentException($"Остановка {Position}: число вошедших должно быть целым и неотрицательным.");
            boarded = count;
        }
        return new(Position, planned, actual, boarded, StopId);
    }
}

internal static class EditorFormat
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    public static string DateTimeText(DateTime? date) => date?.ToString("dd.MM.yyyy HH:mm", Culture) ?? "";

    public static bool TryDateTime(string text, out DateTime date) =>
        DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy HH:mm", Culture, DateTimeStyles.None, out date);
}
