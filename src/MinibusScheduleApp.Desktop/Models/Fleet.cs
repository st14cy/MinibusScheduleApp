namespace MinibusScheduleApp.Desktop.Models;

public sealed class Owner
{
    public int Id { get; set; }
    public required string FullName { get; set; }
}

public sealed class Driver
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public DateOnly LicenseIssuedOn { get; set; }
}

public sealed class Manufacturer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Country { get; set; }
}

public sealed class VehicleModel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;
}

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
