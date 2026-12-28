using Microsoft.EntityFrameworkCore;

namespace MinibusScheduleApp.Desktop.Data;

public sealed class ReportService(IDbContextFactory<MinibusDbContext> factory)
{
    public async Task<List<ReplacementRow>> ReplacementAsync(int year)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<ReplacementRow>($"""
            WITH candidates AS (
                SELECT m.number AS "Number", o.full_name AS "Owner", vm.name AS "Model",
                       m.production_year AS "ProductionYear", m.produced_on AS "ProductionDate",
                       (m.produced_on + interval '10 years')::date + 1 AS "ReplacementDate"
                FROM minibuses m
                JOIN owners o ON o.id = m.owner_id
                JOIN vehicle_models vm ON vm.id = m.vehicle_model_id
            )
            SELECT * FROM candidates
            WHERE extract(year FROM "ReplacementDate") = {year}
               OR ("ProductionDate" IS NULL AND "ProductionYear" BETWEEN {year - 11} AND {year - 10})
            ORDER BY "ReplacementDate" NULLS LAST, "Number"
            """).ToListAsync();
    }

    public async Task<List<DurationRow>> DurationAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DurationRow>($"""
            WITH per_trip AS (
                SELECT t.route_id,
                       extract(epoch FROM (
                           max(s.planned_arrival) FILTER (WHERE s.position = 10)
                           - min(s.planned_arrival) FILTER (WHERE s.position = 1)
                       )) / 60 AS minutes
                FROM trips t JOIN trip_stops s ON s.trip_id = t.id
                GROUP BY t.id
                HAVING count(*) = 10
            ), per_direction AS (
                SELECT route_id, avg(minutes) AS minutes, count(*) AS trips
                FROM per_trip GROUP BY route_id
            ), ranked AS (
                SELECT *, min(minutes) OVER () AS shortest, max(minutes) OVER () AS longest
                FROM per_direction
            )
            SELECT m.route_number AS "RouteNumber", r.direction AS "Direction",
                   round(a.minutes, 2) AS "Minutes", a.trips AS "TripCount",
                   a.minutes = a.shortest AS "IsShortest", a.minutes = a.longest AS "IsLongest"
            FROM ranked a JOIN routes r ON r.id = a.route_id JOIN minibuses m ON m.id = r.minibus_id
            WHERE a.minutes = a.shortest OR a.minutes = a.longest
            ORDER BY a.minutes, m.route_number, r.direction
            """).ToListAsync();
    }

    public async Task<List<RevenueRow>> RevenueAsync(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ArgumentException("Дата окончания должна быть не раньше даты начала.");
        var days = to.DayNumber - from.DayNumber + 1;

        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<RevenueRow>($"""
            WITH per_trip AS (
                SELECT t.id, r.minibus_id, r.direction, t.service_date,
                       count(s.boarded_passengers) = 10 AS complete,
                       coalesce(sum(s.boarded_passengers) * t.fare, 0) AS revenue
                FROM trips t JOIN routes r ON r.id = t.route_id
                LEFT JOIN trip_stops s ON s.trip_id = t.id
                WHERE t.service_date BETWEEN {from} AND {to}
                GROUP BY t.id, r.minibus_id, r.direction
            ), per_day AS (
                SELECT minibus_id, service_date, bool_and(complete) AS complete,
                       coalesce(sum(revenue) FILTER (WHERE direction = 1), 0) AS forward,
                       coalesce(sum(revenue) FILTER (WHERE direction = 2), 0) AS reverse
                FROM per_trip GROUP BY minibus_id, service_date
            ), totals AS (
                SELECT minibus_id, count(*) FILTER (WHERE NOT complete) AS incomplete,
                       coalesce(sum(forward) FILTER (WHERE complete), 0) AS forward,
                       coalesce(sum(reverse) FILTER (WHERE complete), 0) AS reverse
                FROM per_day GROUP BY minibus_id
            )
            SELECT m.route_number AS "RouteNumber", coalesce(t.forward, 0) AS "Forward",
                   coalesce(t.reverse, 0) AS "Reverse", coalesce(t.forward + t.reverse, 0) AS "Total",
                   coalesce(t.incomplete, 0) AS "IncompleteDays",
                   CASE WHEN coalesce(t.incomplete, 0) = 0
                        THEN round(coalesce(t.forward + t.reverse, 0) / {days}, 2)
                   END AS "DailyAverage"
            FROM minibuses m LEFT JOIN totals t ON t.minibus_id = m.id
            ORDER BY m.route_number
            """).ToListAsync();
    }

    public async Task<List<DelayRow>> DelaysAsync(string routeNumber)
    {
        var number = routeNumber.Trim();
        if (number.Length == 0)
            throw new ArgumentException("Укажите номер маршрута.");

        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DelayRow>($"""
            SELECT d.id AS "DriverId", d.full_name AS "Driver",
                   coalesce(sum(greatest(extract(epoch FROM s.actual_arrival - s.planned_arrival), 0))
                       FILTER (WHERE s.actual_arrival IS NOT NULL), 0) AS "Seconds",
                   count(s.actual_arrival) AS "ActualCount", count(s.position) AS "PlannedCount"
            FROM trips t JOIN drivers d ON d.id = t.driver_id
            JOIN routes r ON r.id = t.route_id JOIN minibuses m ON m.id = r.minibus_id
            LEFT JOIN trip_stops s ON s.trip_id = t.id
            WHERE m.route_number = {number}
            GROUP BY d.id
            ORDER BY "Seconds" DESC, d.full_name, d.id
            """).ToListAsync();
    }
}

public sealed record ReplacementRow(string Number, string Owner, string Model,
    int ProductionYear, DateOnly? ProductionDate, DateOnly? ReplacementDate);

public sealed record DurationRow(string RouteNumber, int Direction, decimal Minutes,
    long TripCount, bool IsShortest, bool IsLongest);

public sealed record RevenueRow(string RouteNumber, decimal Forward, decimal Reverse, decimal Total,
    long IncompleteDays, decimal? DailyAverage);

public sealed record DelayRow(int DriverId, string Driver, decimal Seconds, long ActualCount, long PlannedCount);
