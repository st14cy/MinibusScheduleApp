namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record MinibusCard(int Id, string Number, string RouteNumber, int OwnerId, int DriverId,
    int ModelId, int ProductionYear, DateOnly? ProductionDate, decimal Fare, int[] ForwardStops, int[] ReverseStops);
