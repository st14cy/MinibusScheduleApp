namespace MinibusScheduleApp.Desktop.Models;

public sealed class VehicleModel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;
}
