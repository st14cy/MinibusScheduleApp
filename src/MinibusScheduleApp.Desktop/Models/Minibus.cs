namespace MinibusScheduleApp.Desktop.Models;

public sealed class Minibus
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public required string RouteNumber { get; set; }
    public int OwnerId { get; set; }
    public Owner Owner { get; set; } = null!;
    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;
    public int VehicleModelId { get; set; }
    public VehicleModel VehicleModel { get; set; } = null!;
    public int ProductionYear { get; set; }
    public DateOnly? ProducedOn { get; set; }
    public decimal Fare { get; set; }
}
