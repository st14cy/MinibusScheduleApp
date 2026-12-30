using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed record ScheduleItem(TripRow Trip)
{
    public int Id => Trip.Id;
    public string Direction => Trip.Direction == Models.Direction.Forward ? "Прямое" : "Обратное";
    public string Stops => Trip.FirstStop is { } first && Trip.LastStop is { } last && first != last
        ? $"{first}, {last}"
        : Trip.FirstStop ?? "";
    public string Actual => Trip.FilledStops == 0 ? "Нет факта" : $"{Trip.FilledStops} из 10";
}
