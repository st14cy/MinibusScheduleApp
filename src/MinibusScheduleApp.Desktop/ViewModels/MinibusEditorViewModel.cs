using MinibusScheduleApp.Desktop.Services;
using System.ComponentModel.DataAnnotations;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class MinibusEditorViewModel : DataViewModel
{
    private readonly IFleetService fleet;
    private readonly int id;
    private bool showsDirections;
    private string routeNumber = "";
    private int? manufacturerId;
    private int? modelId;
    private string newStopName = "";
    private IReadOnlyList<ReferenceRow> allModels = [];

    public MinibusEditorViewModel(FileLogger logger, IFleetService fleet, int id) : base(logger)
    {
        this.fleet = fleet;
        this.id = id;
        OpenDirectionsCommand = new AsyncCommand(_ =>
        {
            ShowsDirections = true;
            return Task.CompletedTask;
        });
        BackToCardCommand = new AsyncCommand(_ =>
        {
            ShowsDirections = false;
            return Task.CompletedTask;
        });
        AddStopCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            await fleet.SaveReferenceAsync(ReferenceKind.Stop, new ReferenceRow(0, NewStopName));
            var knownIds = Stops.Select(stop => stop.Id).ToHashSet();
            foreach (var stop in await fleet.ListAsync(ReferenceKind.Stop))
                if (knownIds.Add(stop.Id))
                    Stops.Add(stop);
            NewStopName = "";
            Status = "Остановка добавлена в справочник.";
        }));
        BackToListCommand = new AsyncCommand(_ =>
        {
            Cancelled?.Invoke();
            return Task.CompletedTask;
        });
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            var productionDate = ProductionDate is { } date ? DateOnly.FromDateTime(date) : (DateOnly?)null;
            if (string.IsNullOrWhiteSpace(ProductionYear) && productionDate is { } knownDate)
                ProductionYear = knownDate.Year.ToString();
            if (!int.TryParse(ProductionYear, out var year))
                throw new ValidationException("Введите год выпуска целым числом.");
            if (!decimal.TryParse(Fare, NumberStyles.AllowDecimalPoint, EditorFormat.Culture, out var fare))
                throw new ValidationException("Введите тариф в рублях, например 60 или 60,50.");

            await fleet.SaveMinibusAsync(new MinibusCard(id, Number, RouteNumber, OwnerId ?? 0, DriverId ?? 0, ModelId ?? 0,
                year, productionDate, fare,
                Directions.Select(x => x.Forward ?? 0).ToArray(), Directions.Select(x => x.Reverse ?? 0).ToArray()));
            Saved?.Invoke();
        }));
    }

    public event Action? Saved;
    public event Action? Cancelled;
    public ICommand SaveCommand { get; }
    public ICommand OpenDirectionsCommand { get; }
    public ICommand AddStopCommand { get; }
    public ICommand BackToCardCommand { get; }
    public ICommand BackToListCommand { get; }
    public string Title => id == 0 ? "Новая маршрутка" : "Карточка маршрутки";
    public bool ShowsCard => !ShowsDirections;
    public bool ShowsDirections
    {
        get => showsDirections;
        private set
        {
            Set(ref showsDirections, value);
            Notify(nameof(ShowsCard));
        }
    }
    public IReadOnlyList<ReferenceRow> Owners { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Drivers { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Manufacturers { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Models => ManufacturerId is { } manufacturer
        ? allModels.Where(model => model.ManufacturerId == manufacturer).ToArray()
        : [];
    public ObservableCollection<ReferenceRow> Stops { get; } = [];
    public string NewStopName
    {
        get => newStopName;
        set => Set(ref newStopName, value);
    }
    public IReadOnlyList<DirectionStop> Directions { get; private set; } = [];
    public string Number { get; set; } = "";
    public string RouteNumber
    {
        get => routeNumber;
        set => Set(ref routeNumber, value);
    }
    public int? OwnerId { get; set; }
    public int? DriverId { get; set; }
    public int? ManufacturerId
    {
        get => manufacturerId;
        set
        {
            if (manufacturerId == value)
                return;
            Set(ref manufacturerId, value);
            ModelId = null;
            Notify(nameof(Models));
            Notify(nameof(HasManufacturer));
        }
    }

    public bool HasManufacturer => ManufacturerId.HasValue;
    public int? ModelId
    {
        get => modelId;
        set => Set(ref modelId, value);
    }
    public string ProductionYear { get; set; } = "";
    public DateTime? ProductionDate { get; set; }
    public string Fare { get; set; } = "";

    public Task LoadAsync() => ReadAsync(async () =>
    {
        Owners = await fleet.ListAsync(ReferenceKind.Owner);
        Drivers = await fleet.ListAsync(ReferenceKind.Driver);
        Manufacturers = await fleet.ListAsync(ReferenceKind.Manufacturer);
        allModels = await fleet.ListAsync(ReferenceKind.Model);
        Stops.Clear();
        foreach (var stop in await fleet.ListAsync(ReferenceKind.Stop))
            Stops.Add(stop);
        Notify(nameof(Owners));
        Notify(nameof(Drivers));
        Notify(nameof(Manufacturers));
        Notify(nameof(Models));

        MinibusCard? card = id == 0 ? null : await fleet.GetMinibusAsync(id);
        if (card is not null)
        {
            Number = card.Number;
            RouteNumber = card.RouteNumber;
            OwnerId = card.OwnerId;
            DriverId = card.DriverId;
            ManufacturerId = allModels.SingleOrDefault(x => x.Id == card.ModelId)?.ManufacturerId;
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
        Status = Owners.Count == 0 || Drivers.Count == 0 || Manufacturers.Count == 0 || allModels.Count == 0 || Stops.Count == 0
            ? "Сначала заполните справочники владельцев, водителей, производителей, марок и остановок."
            : "";
    });
}
