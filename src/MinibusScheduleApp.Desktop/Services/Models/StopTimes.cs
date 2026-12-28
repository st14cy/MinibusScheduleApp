namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record StopTimes(short Position, DateTime Planned, DateTime? Actual, int? Boarded, int? StopId = null);
