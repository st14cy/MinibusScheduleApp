namespace MinibusScheduleApp.Desktop.Models;

public sealed class Driver
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public DateOnly LicenseIssuedOn { get; set; }
}
