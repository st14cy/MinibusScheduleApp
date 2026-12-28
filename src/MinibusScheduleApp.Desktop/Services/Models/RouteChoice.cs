using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Services.Models;

public sealed record RouteChoice(int Id, string Number, Direction Direction, string Driver, decimal Fare)
{
    public string Label => $"{Number} · {(Direction == Direction.Forward ? "Прямое" : "Обратное")}";
}
