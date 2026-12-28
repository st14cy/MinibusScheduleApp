namespace MinibusScheduleApp.Desktop.Models;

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
