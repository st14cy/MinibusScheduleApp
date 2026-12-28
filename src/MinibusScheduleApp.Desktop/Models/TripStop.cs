namespace MinibusScheduleApp.Desktop.Models;

public sealed class TripStop
{
    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    public short Position { get; set; }
    public int StopId { get; set; }
    public Stop Stop { get; set; } = null!;
    public DateTime PlannedArrival { get; set; }
    public DateTime? ActualArrival { get; set; }
    public int? BoardedPassengers { get; set; }
}
