using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Data;

public sealed record TripRow(
    int Id,
    string RouteNumber,
    int TripNumber,
    Direction Direction,
    string? FirstStop,
    string? LastStop,
    string Driver,
    DateTime? Departure,
    int FilledStops);

public sealed record TripDetails(
    int Id,
    int RouteId,
    string RouteNumber,
    int TripNumber,
    Direction Direction,
    DateOnly ServiceDate,
    string MinibusNumber,
    string Driver,
    decimal Fare,
    IReadOnlyList<TripStopRow> Stops);

public sealed record TripStopRow(
    short Position,
    string Stop,
    DateTime PlannedArrival,
    DateTime? ActualArrival,
    int? BoardedPassengers)
{
    public string Status => (ActualArrival.HasValue, BoardedPassengers.HasValue) switch
    {
        (true, true) => "Заполнено",
        (false, false) => "Нет факта",
        _ => "Заполнено частично"
    };
}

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
