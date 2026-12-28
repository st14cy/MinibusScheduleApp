namespace MinibusScheduleApp.Desktop.Models;

public enum Direction
{
    Forward = 1,
    Reverse = 2
}

public sealed class Route
{
    public int Id { get; set; }
    public int MinibusId { get; set; }
    public Minibus Minibus { get; set; } = null!;
    public Direction Direction { get; set; }
    public ICollection<RouteStop> Stops { get; } = new List<RouteStop>();
}

public sealed class Stop
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public sealed class RouteStop
{
    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
    public short Position { get; set; }
    public int StopId { get; set; }
    public Stop Stop { get; set; } = null!;
}

public sealed class Trip
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
    public DateOnly ServiceDate { get; set; }
    public int Number { get; set; }
    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;
    public decimal Fare { get; set; }
    public ICollection<TripStop> Stops { get; } = new List<TripStop>();
}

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
