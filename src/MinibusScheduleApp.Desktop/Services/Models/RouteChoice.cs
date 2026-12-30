using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record RouteChoice(int Id, string Number, Direction Direction, decimal Fare, int DriverId);
