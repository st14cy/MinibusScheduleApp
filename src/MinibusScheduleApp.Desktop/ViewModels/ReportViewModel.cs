using MinibusScheduleApp.Desktop.Services;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class ReportViewModel : DataViewModel
{
    private readonly IReportService reports;
    private int selectedReport;
    private DataView? result;
    private string search = "";

    public ReportViewModel(FileLogger logger, IReportService reports) : base(logger)
    {
        this.reports = reports;
        GenerateCommand = new AsyncCommand(_ => GenerateAsync());
    }

    public int SelectedReport
    {
        get => selectedReport;
        set
        {
            if (value == selectedReport)
                return;
            Set(ref selectedReport, value);
            Result = null;
            Search = "";
            Status = "";
            Notify(nameof(ShowsPeriod));
            Notify(nameof(ShowsRoute));
            Notify(nameof(Description));
            Notify(nameof(Heading));
        }
    }

    public bool ShowsPeriod => SelectedReport == 2;
    public bool ShowsRoute => SelectedReport == 3;
    public string Heading => SelectedReport switch
    {
        0 => "Замена маршруток",
        1 => "Длительность маршрутов",
        2 => "Средняя ежедневная выручка",
        3 => "Опоздания водителей",
        _ => ""
    };
    public string Description => SelectedReport switch
    {
        0 => $"Маршрутки, срок замены которых наступает в {DateTime.Today.Year} году.",
        1 => "Длительность по плану от первой до десятой остановки, в минутах.",
        2 => "Даты включаются в период. Дни без рейсов учитываются с нулевой выручкой.",
        3 => "Сумма положительных задержек по обоим направлениям выбранного маршрута.",
        _ => ""
    };
    public DateTime? From { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime? To { get; set; } = DateTime.Today;
    public string RouteNumber { get; set; } = "";
    public ICommand GenerateCommand { get; }
    public string Search
    {
        get => search;
        set
        {
            Set(ref search, value);
            ApplySearch();
        }
    }

    public DataView? Result
    {
        get => result;
        private set
        {
            Set(ref result, value);
            ApplySearch();
        }
    }

    private void ApplySearch()
    {
        if (Result is not { Table: { } table } view)
            return;

        var term = Search.Trim();
        var pattern = string.Concat(term.Select(character => character switch
        {
            '\'' => "''",
            '[' or ']' or '%' or '*' => $"[{character}]",
            _ => character.ToString()
        }));
        view.RowFilter = term.Length == 0 ? "" : string.Join(" OR ",
            table.Columns.Cast<DataColumn>().Select(column => $"[{column.ColumnName}] LIKE '%{pattern}%'"));
    }

    private Task GenerateAsync() => ReadAsync(async () =>
    {
        int report = SelectedReport;
        Result = null;
        var (table, message) = report switch
        {
            0 => (await ReplacementAsync(), (string?)null),
            1 => (await DurationAsync(), null),
            2 => (await RevenueAsync(), null),
            3 => await DelaysAsync(),
            _ => throw new ValidationException("Выберите отчёт.")
        };
        if (report != SelectedReport)
            return;
        Result = table.DefaultView;
        Status = message ?? (table.Rows.Count == 0 ? "Нет данных для отчёта." : "");
    });

    private async Task<DataTable> ReplacementAsync()
    {
        var table = Table("Маршрутка", "Владелец", "Марка", "Выпуск", "Дата замены");
        foreach (var row in await reports.ReplacementAsync(DateTime.Today.Year))
            table.Rows.Add(row.Number, row.Owner, row.Model,
                row.ProductionDate?.ToString("dd.MM.yyyy") ?? row.ProductionYear.ToString(),
                row.ReplacementDate?.ToString("dd.MM.yyyy") ?? "Уточнить дату выпуска");
        return table;
    }

    private async Task<DataTable> DurationAsync()
    {
        var table = Table("Маршрут", "Направление", "Средняя длительность, мин", "Рейсов", "Результат");
        foreach (var row in await reports.DurationAsync())
            table.Rows.Add(row.RouteNumber, row.Direction == 1 ? "Прямое" : "Обратное",
                Number(row.Minutes), row.TripCount.ToString(),
                row.IsShortest && row.IsLongest ? "Минимум и максимум" : row.IsShortest ? "Минимум" : "Максимум");
        return table;
    }

    private async Task<DataTable> RevenueAsync()
    {
        if (From is not { } from || To is not { } to)
            throw new ValidationException("Укажите обе даты отчёта.");
        var table = Table("Маршрут", "Прямое, ₽", "Обратное, ₽", "Сумма полных дней, ₽", "Неполных дней", "Средняя за день, ₽");
        foreach (var row in await reports.RevenueAsync(DateOnly.FromDateTime(from), DateOnly.FromDateTime(to)))
            table.Rows.Add(row.RouteNumber, Number(row.Forward), Number(row.Reverse), Number(row.Total),
                row.IncompleteDays.ToString(), row.DailyAverage is { } average ? Number(average) : "Недостаточно данных");
        return table;
    }

    private async Task<(DataTable Table, string? Message)> DelaysAsync()
    {
        var table = Table("Водитель", "Суммарное опоздание, мин", "Прибытий с фактом", "Плановых прибытий");
        var rows = await reports.DelaysAsync(RouteNumber);
        if (rows.Count == 0 || rows.All(row => row.ActualCount == 0))
            return (table, "На этом маршруте нет фактических прибытий.");

        var maximum = rows.Max(row => row.Seconds);
        if (maximum == 0)
            return (table, "На этом маршруте опозданий нет.");

        foreach (var row in rows.Where(row => row.Seconds == maximum))
            table.Rows.Add(row.Driver, Number(row.Seconds / 60), row.ActualCount.ToString(), row.PlannedCount.ToString());
        return (table, null);
    }

    private static string Number(decimal value) => value.ToString("0.##", EditorFormat.Culture);

    private static DataTable Table(params string[] columns)
    {
        var table = new DataTable { Locale = EditorFormat.Culture };
        foreach (var column in columns)
            table.Columns.Add(column, typeof(string));
        return table;
    }
}
