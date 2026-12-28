using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Models;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class TripService(IDbContextFactory<MinibusDbContext> factory) : ITripService
{
    public async Task<IReadOnlyList<RouteChoice>> ListRoutesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Set<Route>().OrderBy(x => x.Minibus.RouteNumber).ThenBy(x => x.Direction)
            .Select(x => new RouteChoice(x.Id, x.Minibus.RouteNumber, x.Direction, x.Minibus.Driver.FullName, x.Minibus.Fare))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PlanStop>> ListStopsAsync(int routeId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Set<RouteStop>().Where(x => x.RouteId == routeId).OrderBy(x => x.Position)
            .Select(x => new PlanStop(x.Position, x.StopId, x.Stop.Name)).ToListAsync();
    }

    public async Task<int> SaveAsync(TripPlan plan)
    {
        var times = plan.Stops.OrderBy(x => x.Position).ToArray();
        if (plan.Number <= 0)
            throw new ArgumentException("Номер рейса должен быть положительным целым числом.");
        if (times.Length != 10 || times.Where((stop, index) => stop.Position != index + 1).Any())
            throw new ArgumentException("В плане рейса должно быть десять остановок по порядку.");
        if (DateOnly.FromDateTime(times[0].Planned) != plan.ServiceDate
            || times.Zip(times.Skip(1)).Any(pair => pair.First.Planned > pair.Second.Planned))
            throw new ArgumentException("Первая остановка должна быть в дату рейса. Проверьте порядок дат и времени.");
        if (times.Any(x => x.Boarded < 0))
            throw new ArgumentException("Количество вошедших не может быть отрицательным.");

        await using var db = await factory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        Trip trip;
        if (plan.Id == 0)
        {
            var route = await db.Set<Route>().Include(x => x.Minibus).ThenInclude(x => x.Driver).Include(x => x.Stops)
                .SingleOrDefaultAsync(x => x.Id == plan.RouteId) ?? throw new ArgumentException("Выберите маршрут.");
            var minibus = route.Minibus;
            if (minibus.ProducedOn is not { } produced || plan.ServiceDate < produced || plan.ServiceDate > produced.AddYears(10))
                throw new ArgumentException("Уточните дату выпуска. На дату рейса маршрутка должна быть не старше 10 лет.");
            if (plan.ServiceDate <= minibus.Driver.LicenseIssuedOn.AddYears(3))
                throw new ArgumentException("На дату рейса стаж водителя должен быть больше трёх лет.");
            trip = new Trip
            {
                RouteId = route.Id, DriverId = minibus.DriverId, Fare = minibus.Fare,
                Number = plan.Number, ServiceDate = plan.ServiceDate
            };
            foreach (var routeStop in route.Stops)
                trip.Stops.Add(new TripStop { Position = routeStop.Position, StopId = routeStop.StopId });
            db.Add(trip);
        }
        else
        {
            trip = await db.Trips.Include(x => x.Stops).SingleOrDefaultAsync(x => x.Id == plan.Id)
                ?? throw new ArgumentException("Рейс больше не доступен.");
        }

        if (trip.Stops.Count != times.Length)
            throw new ArgumentException("В рейсе не хватает остановок.");

        foreach (var stop in trip.Stops)
        {
            var time = times[stop.Position - 1];
            if (time.StopId is { } stopId && stopId != stop.StopId)
                throw new ArgumentException("Остановки маршрута изменились. Загрузите их заново.");
            stop.PlannedArrival = DateTime.SpecifyKind(time.Planned, DateTimeKind.Unspecified);
            stop.ActualArrival = time.Actual is { } actual ? DateTime.SpecifyKind(actual, DateTimeKind.Unspecified) : null;
            stop.BoardedPassengers = time.Boarded;
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return trip.Id;
    }
}
