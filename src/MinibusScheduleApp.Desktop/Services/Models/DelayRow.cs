namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record DelayRow(int DriverId, string Driver, decimal Seconds, long ActualCount, long PlannedCount);
