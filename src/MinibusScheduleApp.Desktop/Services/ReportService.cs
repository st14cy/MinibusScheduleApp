using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Services.Models;
using MinibusScheduleApp.Desktop.Services.Interfaces;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class ReportService(IDbContextFactory<MinibusDbContext> factory) : IReportService
{
    public async Task<List<ReplacementRow>> ReplacementAsync(int year)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<ReplacementRow>($"""
            WITH candidates AS (
                SELECT m.number AS "Number", o.full_name AS "Owner", vm.name AS "Model",
                       m.production_year AS "ProductionYear", m.produced_on AS "ProductionDate",
                       DATEADD(day, 1, DATEADD(year, 10, m.produced_on)) AS "ReplacementDate"
                FROM dbo.minibuses m
                JOIN dbo.owners o ON o.id = m.owner_id
                JOIN dbo.vehicle_models vm ON vm.id = m.vehicle_model_id
                WHERE m.deleted_at IS NULL
            )
            SELECT * FROM candidates
            WHERE YEAR("ReplacementDate") = {year}
               OR ("ProductionDate" IS NULL AND "ProductionYear" BETWEEN {year - 11} AND {year - 10})
            ORDER BY CASE WHEN "ReplacementDate" IS NULL THEN 1 ELSE 0 END, "ReplacementDate", "Number"
            """).ToListAsync();
    }

    public async Task<List<DurationRow>> DurationAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DurationRow>($"""
            WITH per_trip AS (
                SELECT t.route_id,
                       CAST(DATEDIFF_BIG(millisecond,
                           MAX(CASE WHEN s.position = 1 THEN s.planned_arrival END),
                           MAX(CASE WHEN s.position = 10 THEN s.planned_arrival END)
                       ) / 60000.0 AS decimal(20,6)) AS minutes
                FROM dbo.trips t JOIN dbo.trip_stops s ON s.trip_id = t.id
                WHERE t.deleted_at IS NULL
                GROUP BY t.id, t.route_id
                HAVING count(*) = 10
            ), per_direction AS (
                SELECT route_id, avg(minutes) AS minutes, COUNT_BIG(*) AS trips
                FROM per_trip GROUP BY route_id
            ), ranked AS (
                SELECT *, min(minutes) OVER () AS shortest, max(minutes) OVER () AS longest
                FROM per_direction
            )
            SELECT m.route_number AS "RouteNumber", r.direction AS "Direction",
                   round(a.minutes, 2) AS "Minutes", a.trips AS "TripCount",
                   CAST(CASE WHEN a.minutes = a.shortest THEN 1 ELSE 0 END AS bit) AS "IsShortest",
                   CAST(CASE WHEN a.minutes = a.longest THEN 1 ELSE 0 END AS bit) AS "IsLongest"
            FROM ranked a JOIN dbo.routes r ON r.id = a.route_id JOIN dbo.minibuses m ON m.id = r.minibus_id
            WHERE a.minutes = a.shortest OR a.minutes = a.longest
            ORDER BY a.minutes, m.route_number, r.direction
            """).ToListAsync();
    }

    public async Task<List<RevenueRow>> RevenueAsync(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ValidationException("Дата окончания должна быть не раньше даты начала");
        var days = to.DayNumber - from.DayNumber + 1;

        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<RevenueRow>($"""
            WITH per_trip AS (
                SELECT t.id, r.minibus_id, r.direction, t.service_date,
                       CASE WHEN COUNT(s.boarded_passengers) = 10 THEN 1 ELSE 0 END AS complete,
                       coalesce(SUM(CAST(s.boarded_passengers AS bigint)) * t.fare, 0) AS revenue
                FROM dbo.trips t JOIN dbo.routes r ON r.id = t.route_id
                LEFT JOIN dbo.trip_stops s ON s.trip_id = t.id
                WHERE t.deleted_at IS NULL AND t.service_date BETWEEN {from} AND {to}
                GROUP BY t.id, r.minibus_id, r.direction, t.service_date, t.fare
            ), per_day AS (
                SELECT minibus_id, service_date, MIN(complete) AS complete,
                       SUM(CASE WHEN direction = 1 THEN revenue ELSE 0 END) AS forward,
                       SUM(CASE WHEN direction = 2 THEN revenue ELSE 0 END) AS reverse
                FROM per_trip GROUP BY minibus_id, service_date
            ), totals AS (
                SELECT minibus_id, COUNT_BIG(CASE WHEN complete = 0 THEN 1 END) AS incomplete,
                       SUM(CASE WHEN complete = 1 THEN forward ELSE 0 END) AS forward,
                       SUM(CASE WHEN complete = 1 THEN reverse ELSE 0 END) AS reverse
                FROM per_day GROUP BY minibus_id
            )
            SELECT m.route_number AS "RouteNumber", coalesce(t.forward, 0) AS "Forward",
                   coalesce(t.reverse, 0) AS "Reverse", coalesce(t.forward + t.reverse, 0) AS "Total",
                   coalesce(t.incomplete, 0) AS "IncompleteDays",
                   CASE WHEN coalesce(t.incomplete, 0) = 0
                        THEN round(coalesce(t.forward + t.reverse, 0) / {days}, 2)
                   END AS "DailyAverage"
            FROM dbo.minibuses m LEFT JOIN totals t ON t.minibus_id = m.id
            ORDER BY m.route_number
            """).ToListAsync();
    }

    public async Task<List<DelayRow>> DelaysAsync(string routeNumber)
    {
        var number = routeNumber.Trim();
        if (number.Length == 0)
            throw new ValidationException("Укажите номер маршрута");

        await using var db = await factory.CreateDbContextAsync();
        return await db.Database.SqlQuery<DelayRow>($"""
            SELECT d.id AS "DriverId", d.full_name AS "Driver",
                   SUM(CASE WHEN s.actual_arrival > s.planned_arrival
                            THEN DATEDIFF_BIG(millisecond, s.planned_arrival, s.actual_arrival)
                            ELSE 0 END) / 1000.0 AS "Seconds",
                   COUNT_BIG(s.actual_arrival) AS "ActualCount", COUNT_BIG(s.position) AS "PlannedCount"
            FROM dbo.trips t JOIN dbo.drivers d ON d.id = t.driver_id
            JOIN dbo.routes r ON r.id = t.route_id JOIN dbo.minibuses m ON m.id = r.minibus_id
            LEFT JOIN dbo.trip_stops s ON s.trip_id = t.id
            WHERE m.route_number = {number} AND t.deleted_at IS NULL
            GROUP BY d.id, d.full_name
            ORDER BY "Seconds" DESC, d.full_name, d.id
            """).ToListAsync();
    }
}
