using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Models;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class TripService(IDbContextFactory<MinibusDbContext> factory) : ITripService
{
    public async Task<IReadOnlyList<ReferenceRow>> ListDriversAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Set<Driver>().Where(x => EF.Property<DateTime?>(x, "DeletedAt") == null).OrderBy(x => x.FullName)
            .Select(x => new ReferenceRow(x.Id, x.FullName, null, x.LicenseIssuedOn, null, null)).ToListAsync();
    }

    public async Task<IReadOnlyList<RouteChoice>> ListRoutesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Set<Route>().Where(x => EF.Property<DateTime?>(x.Minibus, "DeletedAt") == null)
            .OrderBy(x => x.Minibus.RouteNumber).ThenBy(x => x.Direction)
            .Select(x => new RouteChoice(x.Id, x.Minibus.RouteNumber, x.Direction, x.Minibus.Fare, x.Minibus.DriverId))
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
            throw new ValidationException("Номер рейса должен быть положительным целым числом");
        if (times.Length == 0 || (plan.Id == 0 &&
            (times.Length != 10 || times.Where((stop, index) => stop.Position != index + 1).Any())))
            throw new ValidationException("В плане рейса должно быть десять остановок по порядку");
        if (DateOnly.FromDateTime(times[0].Planned) != plan.ServiceDate
            || times.Zip(times.Skip(1)).Any(pair => pair.First.Planned > pair.Second.Planned))
            throw new ValidationException("Проверьте порядок дат и времени и укажите для первой остановки дату рейса");
        if (times.Any(x => x.Boarded < 0))
            throw new ValidationException("Количество вошедших не может быть отрицательным");

        await using var db = await factory.CreateDbContextAsync();
        Trip trip;
        if (plan.Id == 0)
        {
            if (await db.Trips.AnyAsync(x => x.ServiceDate == plan.ServiceDate && x.Number == plan.Number))
                throw new ValidationException("На эту дату уже есть рейс с таким номером");
            var route = await db.Set<Route>().Include(x => x.Minibus).Include(x => x.Stops)
                .SingleOrDefaultAsync(x => x.Id == plan.RouteId && EF.Property<DateTime?>(x.Minibus, "DeletedAt") == null)
                ?? throw new ValidationException("Маршрутка больше не доступна");
            if (plan.DriverId is { } driverId && (route.Minibus.DriverId != driverId
                || await db.Minibuses.AnyAsync(x => x.DriverId == driverId && x.Id != route.MinibusId)))
                throw new ValidationException("Переоткройте форму рейса, так как назначение маршрутки изменилось");
            trip = new Trip
            {
                RouteId = route.Id, DriverId = plan.DriverId ?? route.Minibus.DriverId, Fare = route.Minibus.Fare,
                Number = plan.Number, ServiceDate = plan.ServiceDate
            };
            foreach (var routeStop in route.Stops)
                trip.Stops.Add(new TripStop { Position = routeStop.Position, StopId = routeStop.StopId });
            db.Add(trip);
        }
        else
        {
            trip = await db.Trips.Include(x => x.Stops).SingleOrDefaultAsync(x => x.Id == plan.Id)
                ?? throw new ValidationException("Рейс больше не доступен");
        }

        var storedStops = trip.Stops.OrderBy(x => x.Position).ToArray();
        if (!storedStops.Select(x => x.Position).SequenceEqual(times.Select(x => x.Position)))
            throw new ValidationException("Переоткройте рейс, так как его остановки изменились");

        foreach (var (stop, time) in storedStops.Zip(times))
        {
            if (time.StopId is { } stopId && stopId != stop.StopId)
                throw new ValidationException("Загрузите остановки заново, так как маршрут изменился");
            stop.PlannedArrival = DateTime.SpecifyKind(time.Planned, DateTimeKind.Unspecified);
            stop.ActualArrival = time.Actual is { } actual ? DateTime.SpecifyKind(actual, DateTimeKind.Unspecified) : null;
            stop.BoardedPassengers = time.Boarded;
        }
        await db.SaveChangesAsync();
        return trip.Id;
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Database.ExecuteSqlAsync($"UPDATE dbo.trips SET deleted_at = SYSUTCDATETIME() WHERE id = {id} AND deleted_at IS NULL");
    }
}
