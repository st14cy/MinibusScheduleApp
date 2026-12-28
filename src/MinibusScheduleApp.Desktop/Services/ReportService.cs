using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class ReportService(IDbContextFactory<MinibusDbContext> factory) : IReportService
{
    public async Task<List<ReplacementRow>> ReplacementAsync(int year)
    {
        await using var db = await factory.CreateDbContextAsync();
        var candidates = await db.Minibuses
            .Where(x => x.ProductionYear >= year - 11 && x.ProductionYear <= year - 10)
            .Select(x => new { x.Number, Owner = x.Owner.FullName, Model = x.VehicleModel.Name, x.ProductionYear, x.ProducedOn })
            .ToListAsync();

        return candidates.Select(x => new ReplacementRow(x.Number, x.Owner, x.Model, x.ProductionYear, x.ProducedOn,
                x.ProducedOn?.AddYears(10).AddDays(1)))
            .Where(x => x.ReplacementDate is null || x.ReplacementDate.Value.Year == year)
            .OrderBy(x => x.ReplacementDate is null).ThenBy(x => x.ReplacementDate).ThenBy(x => x.Number)
            .ToList();
    }

    public async Task<List<DurationRow>> DurationAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DurationRow>($"""
            WITH per_trip AS (
                SELECT t.route_id,
                       unixepoch(max(s.planned_arrival) FILTER (WHERE s.position = 10))
                           - unixepoch(min(s.planned_arrival) FILTER (WHERE s.position = 1)) AS seconds
                FROM trips t JOIN trip_stops s ON s.trip_id = t.id
                GROUP BY t.id, t.route_id
                HAVING count(*) = 10
            ), per_direction AS (
                SELECT route_id, avg(seconds) AS seconds, count(*) AS trips
                FROM per_trip GROUP BY route_id
            ), ranked AS (
                SELECT *, min(seconds) OVER () AS shortest, max(seconds) OVER () AS longest
                FROM per_direction
            )
            SELECT m.route_number AS RouteNumber, r.direction AS Direction,
                   round(a.seconds / 60.0, 2) AS Minutes, a.trips AS TripCount,
                   a.seconds = a.shortest AS IsShortest, a.seconds = a.longest AS IsLongest
            FROM ranked a JOIN routes r ON r.id = a.route_id JOIN minibuses m ON m.id = r.minibus_id
            WHERE a.seconds = a.shortest OR a.seconds = a.longest
            ORDER BY a.seconds, m.route_number, r.direction
            """).ToListAsync();
    }

    public async Task<List<RevenueRow>> RevenueAsync(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ArgumentException("Дата окончания должна быть не раньше даты начала.");
        var days = to.DayNumber - from.DayNumber + 1;

        await using var db = await factory.CreateDbContextAsync();
        var numbers = await db.Minibuses.OrderBy(x => x.RouteNumber).Select(x => x.RouteNumber).ToListAsync();
        var trips = await db.Trips.Where(x => x.ServiceDate >= from && x.ServiceDate <= to)
            .Select(x => new
            {
                x.Route.Minibus.RouteNumber,
                x.Route.Direction,
                x.ServiceDate,
                x.Fare,
                Filled = x.Stops.Count(s => s.BoardedPassengers != null),
                Boarded = x.Stops.Sum(s => (long?)s.BoardedPassengers) ?? 0L
            }).ToListAsync();

        var byRoute = trips.ToLookup(x => x.RouteNumber);
        var result = new List<RevenueRow>(numbers.Count);
        foreach (var number in numbers)
        {
            var perDay = byRoute[number].GroupBy(x => x.ServiceDate).ToArray();
            var complete = perDay.Where(day => day.All(x => x.Filled == 10)).ToArray();
            var incompleteDays = perDay.Length - complete.Length;
            var forward = complete.Sum(day => day.Where(x => x.Direction == Direction.Forward).Sum(x => x.Fare * x.Boarded));
            var reverse = complete.Sum(day => day.Where(x => x.Direction == Direction.Reverse).Sum(x => x.Fare * x.Boarded));
            var total = forward + reverse;
            result.Add(new RevenueRow(number, forward, reverse, total, incompleteDays,
                incompleteDays == 0 ? Math.Round(total / days, 2, MidpointRounding.AwayFromZero) : null));
        }
        return result;
    }

    public async Task<List<DelayRow>> DelaysAsync(string routeNumber)
    {
        var number = routeNumber.Trim();
        if (number.Length == 0)
            throw new ArgumentException("Укажите номер маршрута.");

        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DelayRow>($"""
            SELECT d.id AS DriverId, d.full_name AS Driver,
                   coalesce(sum(max(unixepoch(s.actual_arrival) - unixepoch(s.planned_arrival), 0)), 0) AS Seconds,
                   count(s.actual_arrival) AS ActualCount, count(s.position) AS PlannedCount
            FROM trips t JOIN drivers d ON d.id = t.driver_id
            JOIN routes r ON r.id = t.route_id JOIN minibuses m ON m.id = r.minibus_id
            LEFT JOIN trip_stops s ON s.trip_id = t.id
            WHERE m.route_number = {number}
            GROUP BY d.id, d.full_name
            ORDER BY Seconds DESC, d.full_name, d.id
            """).ToListAsync();
    }
}
