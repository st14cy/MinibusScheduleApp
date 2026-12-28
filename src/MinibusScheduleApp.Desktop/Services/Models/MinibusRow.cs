namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record MinibusRow(
    int Id,
    string Number,
    string Model,
    string Owner,
    string Driver,
    int ProductionYear,
    DateOnly? ProductionDate,
    decimal Fare,
    string RouteNumber)
{
    public string Production => ProductionDate?.ToString("dd.MM.yyyy") ?? ProductionYear.ToString();
}
