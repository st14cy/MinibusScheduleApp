using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class CatalogViewModel : DataViewModel
{
    private readonly IScheduleReader reader;
    private readonly IFleetService fleet;
    private IReadOnlyList<MinibusRow> minibuses = [];
    private string search = "";
    private MinibusEditorViewModel? editor;

    public CatalogViewModel(IScheduleReader reader, IFleetService fleet)
    {
        this.reader = reader;
        this.fleet = fleet;
        RefreshCommand = new AsyncCommand(_ => RefreshAsync());
        AddCommand = new AsyncCommand(_ => EditAsync(0));
        OpenCommand = new AsyncCommand(row => row is MinibusRow minibus ? EditAsync(minibus.Id) : Task.CompletedTask);
        DeleteCommand = new AsyncCommand(row => row is MinibusRow minibus ? ReadAsync(async () =>
        {
            await fleet.DeleteMinibusAsync(minibus.Id);
            minibuses = minibuses.Where(x => x.Id != minibus.Id).ToArray();
            Notify(nameof(Rows));
            Status = "Маршрутка удалена.";
        }) : Task.CompletedTask);
    }

    public Task RefreshAsync() => ReadAsync(async () =>
        {
            minibuses = await reader.ListMinibusesAsync(CancellationToken.None);
            Notify(nameof(Rows));
            Status = minibuses.Count == 0 ? "В справочнике пока нет маршруток." : "";
        });

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand OpenCommand { get; }
    public ICommand DeleteCommand { get; }

    public MinibusEditorViewModel? Editor
    {
        get => editor;
        private set => Set(ref editor, value);
    }

    private async Task EditAsync(int id)
    {
        var next = new MinibusEditorViewModel(fleet, id);
        next.Saved += () => Editor = null;
        next.Cancelled += () => Editor = null;
        Editor = next;
        await next.LoadAsync();
    }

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
