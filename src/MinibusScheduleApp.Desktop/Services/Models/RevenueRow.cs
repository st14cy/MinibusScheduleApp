namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record RevenueRow(string RouteNumber, decimal Forward, decimal Reverse, decimal Total,
    long IncompleteDays, decimal? DailyAverage);
