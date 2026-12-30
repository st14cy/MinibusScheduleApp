using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services.Interfaces;

public interface IScheduleReader
{
    Task<DateOnly?> GetLatestServiceDateAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<TripRow>> ListTripsAsync(DateOnly date, CancellationToken cancellationToken);
    Task<IReadOnlyList<TripDetails>> ListTripDetailsAsync(DateOnly date, CancellationToken cancellationToken);
    Task<TripDetails?> GetTripAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<MinibusRow>> ListMinibusesAsync(CancellationToken cancellationToken);
}
