using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop;

public sealed class MainWindowViewModel(ScheduleViewModel schedule, CatalogViewModel catalog, ReportViewModel reports)
{
    public ScheduleViewModel Schedule { get; } = schedule;
    public CatalogViewModel Catalog { get; } = catalog;
    public ReportViewModel Reports { get; } = reports;
}

public abstract class DataViewModel : INotifyPropertyChanged
{
    private bool isBusy;
    private string status = "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public string Status
    {
        get => status;
        protected set => Set(ref status, value);
    }

    protected void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        Notify(property);
    }

    protected void Notify(string? property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));

    protected async Task ReadAsync(Func<Task> query)
    {
        if (isBusy)
            return;

        if (string.IsNullOrWhiteSpace(App.ConnectionString))
        {
            Status = "Для чтения данных укажите MINIBUS_DB_CONNECTION.";
            return;
        }

        isBusy = true;
        Status = "Загрузка…";
        try
        {
            await query();
        }
        catch (ArgumentException exception)
        {
            Status = exception.Message;
        }
        catch (Exception exception)
        {
            Trace.TraceError("Ошибка чтения данных ({0}).", exception.GetType().Name);
            var databaseError = exception as PostgresException ?? (exception as DbUpdateException)?.InnerException as PostgresException;
            Status = databaseError?.ConstraintName switch
            {
                "ck_trip_minibus_eligible" => "Уточните дату выпуска. На дату рейса маршрутка должна быть не старше 10 лет.",
                "ck_trip_driver_experience" => "На дату рейса стаж водителя должен быть больше трёх лет.",
                _ when databaseError?.SqlState == PostgresErrorCodes.UniqueViolation => "Запись с таким номером или названием уже существует.",
                _ when databaseError?.SqlState == PostgresErrorCodes.ForeignKeyViolation => "Связанная запись изменилась. Обновите список и повторите.",
                _ => "Операция не выполнена. Проверьте подключение и схему PostgreSQL."
            };
        }
        finally
        {
            isBusy = false;
        }
    }
}

public sealed class ScheduleViewModel : DataViewModel
{
    private readonly ScheduleReader reader;
    private IReadOnlyList<TripRow> trips = [];
    private DateTime? serviceDate = DateTime.Today;
    private string? routeNumber;
    private DirectionOption? selectedDirection;
    private TripDetails? details;

    public ScheduleViewModel(ScheduleReader reader)
    {
        this.reader = reader;
        selectedDirection = Directions[0];
        RefreshCommand = new AsyncCommand(_ => RefreshAsync());
        ResetCommand = new AsyncCommand(_ => ResetAsync());
        OpenTripCommand = new AsyncCommand(row => row is ScheduleItem item ? OpenTripAsync(item.Id) : Task.CompletedTask);
        CloseTripCommand = new AsyncCommand(_ =>
        {
            Details = null;
            return Task.CompletedTask;
        });
    }

    public ICommand RefreshCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand OpenTripCommand { get; }
    public ICommand CloseTripCommand { get; }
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

    public TripDetails? Details
    {
        get => details;
        private set
        {
            Set(ref details, value);
            Notify(nameof(IsTripOpen));
            Notify(nameof(IsScheduleOpen));
            Notify(nameof(DetailsTitle));
        }
    }

    public bool IsTripOpen => Details is not null;
    public bool IsScheduleOpen => Details is null;
    public string DetailsTitle => Details is { } trip ? $"Маршрут {trip.RouteNumber} · Рейс № {trip.TripNumber}" : "";

    public Task RefreshAsync()
    {
        if (ServiceDate is not { } date)
        {
            Status = "Выберите дату обслуживания.";
            return Task.CompletedTask;
        }

        return ReadAsync(async () =>
        {
            var result = await reader.ListTripsAsync(DateOnly.FromDateTime(date), CancellationToken.None);
            if (ServiceDate != date)
                return;

            trips = result;
            Notify(nameof(RouteNumbers));
            Notify(nameof(Rows));
            Status = trips.Count == 0 ? "На эту дату нет рейсов." : $"Рейсов за дату: {trips.Count}.";
        });
    }

    public Task OpenTripAsync(int id) => ReadAsync(async () =>
    {
        Details = await reader.GetTripAsync(id, CancellationToken.None);
        Status = Details is null ? "Рейс больше не доступен." : $"Остановок: {Details.Stops.Count}.";
    });

    private Task ResetAsync()
    {
        ServiceDate = DateTime.Today;
        RouteNumber = null;
        SelectedDirection = Directions[0];
        return RefreshAsync();
    }
}

public sealed record DirectionOption(string Label, Direction? Value);

public sealed record ScheduleItem(TripRow Trip)
{
    public int Id => Trip.Id;
    public string Direction => Trip.Direction == Models.Direction.Forward ? "Прямое" : "Обратное";
    public string Stops => Trip.FirstStop is { } first && Trip.LastStop is { } last ? $"{first} → {last}" : "";
    public string Actual => Trip.FilledStops == 0 ? "Нет факта" : $"{Trip.FilledStops} из 10";
}

public sealed class CatalogViewModel : DataViewModel
{
    private readonly ScheduleReader reader;
    private IReadOnlyList<MinibusRow> minibuses = [];
    private string search = "";

    public CatalogViewModel(ScheduleReader reader)
    {
        this.reader = reader;
        RefreshCommand = new AsyncCommand(_ => RefreshAsync());
    }

    public Task RefreshAsync() => ReadAsync(async () =>
        {
            minibuses = await reader.ListMinibusesAsync(CancellationToken.None);
            Notify(nameof(Rows));
            Status = minibuses.Count == 0 ? "В справочнике пока нет маршруток." : $"Записей: {minibuses.Count}.";
        });

    public ICommand RefreshCommand { get; }

    public string Search
    {
        get => search;
        set
        {
            Set(ref search, value);
            Notify(nameof(Rows));
        }
    }

    public IReadOnlyList<MinibusRow> Rows => minibuses
        .Where(item => item.Number.Contains(Search, StringComparison.CurrentCultureIgnoreCase)
            || item.Model.Contains(Search, StringComparison.CurrentCultureIgnoreCase))
        .ToArray();
}

internal sealed class AsyncCommand(Func<object?, Task> execute) : ICommand
{
    private bool running;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => !running;

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
            return;

        running = true;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        try
        {
            await execute(parameter);
        }
        finally
        {
            running = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
