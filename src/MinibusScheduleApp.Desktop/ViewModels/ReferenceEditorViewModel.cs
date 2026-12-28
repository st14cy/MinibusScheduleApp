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

    public ReferenceEditorViewModel(IFleetService fleet, ReferenceKind kind)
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
