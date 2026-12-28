namespace MinibusScheduleApp.Desktop.Models;

public sealed class Route
{
    public int Id { get; set; }
    public int MinibusId { get; set; }
    public Minibus Minibus { get; set; } = null!;
    public Direction Direction { get; set; }
    public ICollection<RouteStop> Stops { get; } = new List<RouteStop>();
}
