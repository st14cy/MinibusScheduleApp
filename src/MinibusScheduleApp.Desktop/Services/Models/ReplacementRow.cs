namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record ReplacementRow(string Number, string Owner, string Model,
    int ProductionYear, DateOnly? ProductionDate, DateOnly? ReplacementDate);
