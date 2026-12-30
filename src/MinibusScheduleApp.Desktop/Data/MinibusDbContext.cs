using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Data;

public sealed class MinibusDbContext(DbContextOptions<MinibusDbContext> options) : DbContext(options)
{
    public DbSet<Minibus> Minibuses => Set<Minibus>();
    public DbSet<Trip> Trips => Set<Trip>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Owner>().ToTable("owners");
        model.Entity<Driver>().ToTable("drivers");
        model.Entity<Manufacturer>().ToTable("manufacturers");
        model.Entity<VehicleModel>().ToTable("vehicle_models");
        model.Entity<Minibus>().ToTable("minibuses");
        model.Entity<Route>().ToTable("routes");
        model.Entity<Stop>().ToTable("stops");

        model.Entity<RouteStop>().ToTable("route_stops").HasKey(x => new { x.RouteId, x.Position });
        model.Entity<Trip>().ToTable("trips");
        model.Entity<TripStop>().ToTable("trip_stops").HasKey(x => new { x.TripId, x.Position });

        model.Entity<TripStop>().Property(x => x.PlannedArrival).HasColumnType("timestamp without time zone");
        model.Entity<TripStop>().Property(x => x.ActualArrival).HasColumnType("timestamp without time zone");

        foreach (var entity in model.Model.GetEntityTypes())
        {
            model.Entity(entity.ClrType).Property<DateTime?>("DeletedAt");
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name));
            }
        }
        model.Entity<Trip>().HasQueryFilter(x => EF.Property<DateTime?>(x, "DeletedAt") == null);
    }
}
