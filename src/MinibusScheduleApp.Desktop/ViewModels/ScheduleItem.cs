using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed class ScheduleItem(TripDetails trip, TripStopRow stop)
{
    public TripDetails Trip { get; } = trip;
    public string Direction => Trip.Direction == Models.Direction.Forward ? "Прямое" : "Обратное";
    public EditableTripStop Entry { get; } = new(stop.Position, stop.Stop)
    {
        Planned = EditorFormat.DateTimeText(stop.PlannedArrival),
        Actual = EditorFormat.DateTimeText(stop.ActualArrival),
        Boarded = stop.BoardedPassengers?.ToString() ?? ""
    };

    public bool IsLate => stop.ActualArrival > stop.PlannedArrival;

    public bool Changed => Entry.Planned != EditorFormat.DateTimeText(stop.PlannedArrival)
        || Entry.Actual != EditorFormat.DateTimeText(stop.ActualArrival)
        || Entry.Boarded != (stop.BoardedPassengers?.ToString() ?? "");

    public StopTimes ReadTimes()
    {
        var times = Entry.Parse();
        return times with
        {
            Planned = Entry.Planned == EditorFormat.DateTimeText(stop.PlannedArrival) ? stop.PlannedArrival : times.Planned,
            Actual = Entry.Actual == EditorFormat.DateTimeText(stop.ActualArrival) ? stop.ActualArrival : times.Actual
        };
    }
}
