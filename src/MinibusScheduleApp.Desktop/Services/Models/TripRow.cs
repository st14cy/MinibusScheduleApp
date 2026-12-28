using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Services.Models;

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
