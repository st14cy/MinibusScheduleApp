using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class ScheduleReader(IDbContextFactory<MinibusDbContext> factory) : IScheduleReader
{
    public async Task<DateOnly?> GetLatestServiceDateAsync(CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Trips.OrderByDescending(x => x.ServiceDate)
            .Select(x => (DateOnly?)x.ServiceDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TripRow>> ListTripsAsync(DateOnly date, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Trips.AsNoTracking().Where(trip => trip.ServiceDate == date)
            .OrderBy(trip => trip.Stops.Where(stop => stop.Position == 1)
                .Select(stop => (DateTime?)stop.PlannedArrival).FirstOrDefault())
            .ThenBy(trip => trip.Id)
            .Select(trip => new TripRow(
                trip.Id, trip.Route.Minibus.RouteNumber, trip.Number, trip.Route.Direction,
                trip.Stops.OrderBy(stop => stop.Position).Select(stop => stop.Stop.Name).FirstOrDefault(),
                trip.Stops.OrderByDescending(stop => stop.Position).Select(stop => stop.Stop.Name).FirstOrDefault(),
                trip.Driver.FullName,
                trip.Stops.OrderBy(stop => stop.Position).Select(stop => (DateTime?)stop.PlannedArrival).FirstOrDefault(),
                trip.Stops.Count(stop => stop.ActualArrival != null && stop.BoardedPassengers != null)))
            .ToListAsync(cancellationToken);
    }

    public async Task<TripDetails?> GetTripAsync(int id, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await SelectDetails(db.Trips.AsNoTracking().Where(trip => trip.Id == id))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TripDetails>> ListTripDetailsAsync(DateOnly date, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await SelectDetails(db.Trips.AsNoTracking().Where(trip => trip.ServiceDate == date)
            .OrderBy(trip => trip.Stops.Where(stop => stop.Position == 1)
                .Select(stop => (DateTime?)stop.PlannedArrival).FirstOrDefault()).ThenBy(trip => trip.Id))
            .ToListAsync(cancellationToken);
    }

    private static IQueryable<TripDetails> SelectDetails(IQueryable<MinibusScheduleApp.Desktop.Models.Trip> trips) =>
        trips.Select(trip => new TripDetails(
                trip.Id, trip.RouteId,
                trip.Route.Minibus.RouteNumber, trip.Number, trip.Route.Direction,
                trip.ServiceDate, trip.Route.Minibus.Number, trip.Driver.FullName, trip.Fare,
                trip.Stops.OrderBy(stop => stop.Position)
                    .Select(stop => new TripStopRow(stop.Position, stop.Stop.Name, stop.PlannedArrival,
                        stop.ActualArrival, stop.BoardedPassengers))
                    .ToList()));

    public async Task<IReadOnlyList<MinibusRow>> ListMinibusesAsync(CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Minibuses.AsNoTracking().Where(x => EF.Property<DateTime?>(x, "DeletedAt") == null).OrderBy(minibus => minibus.Number)
            .Select(minibus => new MinibusRow(minibus.Id, minibus.Number, minibus.VehicleModel.Name,
                minibus.Owner.FullName, minibus.Driver.FullName, minibus.ProductionYear, minibus.ProducedOn,
                minibus.Fare, minibus.RouteNumber))
            .ToListAsync(cancellationToken);
    }
}
