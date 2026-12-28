using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class CatalogViewModel : DataViewModel
{
    private readonly IScheduleReader reader;
    private IReadOnlyList<MinibusRow> minibuses = [];
    private string search = "";

    public CatalogViewModel(IScheduleReader reader)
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
