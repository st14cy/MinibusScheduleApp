using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services.Interfaces;

public interface ITripService
{
    Task<IReadOnlyList<RouteChoice>> ListRoutesAsync();
    Task<IReadOnlyList<ReferenceRow>> ListDriversAsync();
    Task<IReadOnlyList<PlanStop>> ListStopsAsync(int routeId);
    Task<int> SaveAsync(TripPlan plan);
    Task DeleteAsync(int id);
}
