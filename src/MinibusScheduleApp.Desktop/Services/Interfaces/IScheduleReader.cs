using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services.Interfaces;

public interface IScheduleReader
{
    Task<IReadOnlyList<TripRow>> ListTripsAsync(DateOnly date, CancellationToken cancellationToken);
    Task<TripDetails?> GetTripAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<MinibusRow>> ListMinibusesAsync(CancellationToken cancellationToken);
}
