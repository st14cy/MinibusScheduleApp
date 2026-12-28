namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record DurationRow(string RouteNumber, int Direction, decimal Minutes,
    long TripCount, bool IsShortest, bool IsLongest);
