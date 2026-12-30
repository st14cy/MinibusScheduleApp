namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record TripPlan(int Id, int RouteId, DateOnly ServiceDate, int Number, IReadOnlyList<StopTimes> Stops, int? DriverId = null);
