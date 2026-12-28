namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record TripStopRow(
    short Position,
    string Stop,
    DateTime PlannedArrival,
    DateTime? ActualArrival,
    int? BoardedPassengers)
{
    public string Status => (ActualArrival.HasValue, BoardedPassengers.HasValue) switch
    {
        (true, true) => "Заполнено",
        (false, false) => "Нет факта",
        _ => "Заполнено частично"
    };
}
