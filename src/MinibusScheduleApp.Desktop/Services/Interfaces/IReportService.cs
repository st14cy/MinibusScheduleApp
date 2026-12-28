using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services.Interfaces;

public interface IReportService
{
    Task<List<ReplacementRow>> ReplacementAsync(int year);
    Task<List<DurationRow>> DurationAsync();
    Task<List<RevenueRow>> RevenueAsync(DateOnly from, DateOnly to);
    Task<List<DelayRow>> DelaysAsync(string routeNumber);
}
