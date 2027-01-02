using MinibusScheduleApp.Desktop.Services;
using System.Windows.Input;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class ReferenceEditorViewModel : DataViewModel
{
    private readonly IFleetService fleet;
    private readonly ReferenceKind kind;
    private IReadOnlyList<ReferenceRow> rows = [];
    private ReferenceRow? selected;
    private bool isEditorOpen;
    private string search = "";

    public ReferenceEditorViewModel(FileLogger logger, IFleetService fleet, ReferenceKind kind) : base(logger)
    {
        this.fleet = fleet;
        this.kind = kind;
        NewCommand = new AsyncCommand(_ =>
        {
            Open(null);
            return Task.CompletedTask;
        });
        OpenCommand = new AsyncCommand(row =>
        {
            if (row is ReferenceRow reference)
                Open(reference);
            return Task.CompletedTask;
        });
        CloseCommand = new AsyncCommand(_ =>
        {
            IsEditorOpen = false;
            Status = rows.Count == 0 ? "Справочник пуст." : "";
            return Task.CompletedTask;
        });
        DeleteCommand = new AsyncCommand(row => row is ReferenceRow reference ? ReadAsync(async () =>
        {
            await fleet.DeleteReferenceAsync(kind, reference.Id);
            await LoadRowsAsync();
            Status = "Запись удалена.";
        }) : Task.CompletedTask);
        SaveCommand = new AsyncCommand(_ => ReadAsync(async () =>
        {
            await fleet.SaveReferenceAsync(kind, new(
                Selected?.Id ?? 0, Name, Country,
                LicenseDate is { } date ? DateOnly.FromDateTime(date) : null, ManufacturerId));
            await LoadRowsAsync();
            IsEditorOpen = false;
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
    public string AddLabel => kind switch
    {
        ReferenceKind.Owner => "Добавить владельца",
        ReferenceKind.Driver => "Добавить водителя",
        ReferenceKind.Manufacturer => "Добавить производителя",
        ReferenceKind.Model => "Добавить марку",
        _ => "Добавить остановку"
    };
    public string CardTitle => Selected?.Name ?? (kind switch
    {
        ReferenceKind.Owner => "Новый владелец",
        ReferenceKind.Driver => "Новый водитель",
        ReferenceKind.Manufacturer => "Новый производитель",
        ReferenceKind.Model => "Новая марка",
        _ => "Новая остановка"
    });
    public bool HasCountry => kind == ReferenceKind.Manufacturer;
    public bool HasLicense => kind == ReferenceKind.Driver;
    public bool HasManufacturer => kind == ReferenceKind.Model;
    public IReadOnlyList<ReferenceRow> Manufacturers { get; private set; } = [];
    public IReadOnlyList<ReferenceRow> Rows => rows
        .Where(x => x.Name.Contains(Search, StringComparison.CurrentCultureIgnoreCase)).ToArray();
    public ICommand NewCommand { get; }
    public ICommand OpenCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand SaveCommand { get; }
    public bool IsListOpen => !IsEditorOpen;

    public bool IsEditorOpen
    {
        get => isEditorOpen;
        private set
        {
            Set(ref isEditorOpen, value);
            Notify(nameof(IsListOpen));
        }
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

    private ReferenceRow? Selected => selected;

    private void Open(ReferenceRow? row)
    {
        selected = row;
        Name = row?.Name ?? "";
        Country = row?.Country ?? "";
        LicenseDate = row?.LicenseDate?.ToDateTime(TimeOnly.MinValue);
        ManufacturerId = row?.ManufacturerId;
        Notify(nameof(Name));
        Notify(nameof(Country));
        Notify(nameof(LicenseDate));
        Notify(nameof(ManufacturerId));
        Notify(nameof(CardTitle));
        Status = "";
        IsEditorOpen = true;
    }

    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public DateTime? LicenseDate { get; set; }
    public int? ManufacturerId { get; set; }

    public Task LoadAsync() => IsEditorOpen ? Task.CompletedTask : ReadAsync(async () =>
    {
        if (HasManufacturer)
        {
            Manufacturers = await fleet.ListAsync(ReferenceKind.Manufacturer);
            Notify(nameof(Manufacturers));
        }
        await LoadRowsAsync();
        Status = rows.Count == 0 ? "Справочник пуст." : "";
    });

    private async Task LoadRowsAsync()
    {
        rows = await fleet.ListAsync(kind);
        Notify(nameof(Rows));
    }
}
