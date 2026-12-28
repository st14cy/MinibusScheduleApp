using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed record EditableTripStop(short Position, string Stop, int? StopId = null)
{
    public string Planned { get; set; } = "";
    public string Actual { get; set; } = "";
    public string Boarded { get; set; } = "";
    public StopTimes? SavedTimes { get; set; }

    public StopTimes Parse(bool planMode)
    {
        DateTime planned;
        if (!planMode && SavedTimes is { } saved)
            planned = saved.Planned;
        else if (!EditorFormat.TryDateTime(Planned, out planned))
            throw new ArgumentException($"Остановка {Position}: введите план в формате ДД.ММ.ГГГГ ЧЧ:ММ.");
        if (planMode && SavedTimes is { } previous)
            return new(Position, planned, previous.Actual, previous.Boarded, StopId);

        DateTime? actual = null;
        if (!string.IsNullOrWhiteSpace(Actual))
        {
            if (!EditorFormat.TryDateTime(Actual, out var time))
                throw new ArgumentException($"Остановка {Position}: проверьте дату и время фактического прибытия.");
            actual = time;
        }
        int? boarded = null;
        if (!string.IsNullOrWhiteSpace(Boarded))
        {
            if (!int.TryParse(Boarded, out var count) || count < 0)
                throw new ArgumentException($"Остановка {Position}: число вошедших должно быть целым и неотрицательным.");
            boarded = count;
        }
        return new(Position, planned, actual, boarded, StopId);
    }
}
