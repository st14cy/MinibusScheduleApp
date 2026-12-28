using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Services.Models;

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
