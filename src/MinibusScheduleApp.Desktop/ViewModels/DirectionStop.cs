namespace MinibusScheduleApp.Desktop.ViewModels;

public sealed record DirectionStop(int Position)
{
    public int? Forward { get; set; }
    public int? Reverse { get; set; }
}
