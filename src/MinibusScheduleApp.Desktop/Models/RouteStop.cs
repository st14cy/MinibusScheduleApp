namespace MinibusScheduleApp.Desktop.Models;

public sealed class RouteStop
{
    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
    public short Position { get; set; }
    public int StopId { get; set; }
    public Stop Stop { get; set; } = null!;
}
