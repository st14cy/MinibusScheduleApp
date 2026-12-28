namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record ReferenceRow(int Id, string Name, string? Country = null,
    DateOnly? LicenseDate = null, int? ManufacturerId = null, string? Manufacturer = null);
