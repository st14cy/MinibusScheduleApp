using Microsoft.EntityFrameworkCore;
using MinibusScheduleApp.Desktop.Models;

namespace MinibusScheduleApp.Desktop.Data;

public enum ReferenceKind { Owner, Driver, Manufacturer, Model, Stop }

public sealed record ReferenceRow(int Id, string Name, string? Country = null,
    DateOnly? LicenseDate = null, int? ManufacturerId = null, string? Manufacturer = null);

public sealed record MinibusCard(int Id, string Number, string RouteNumber, int OwnerId, int DriverId,
    int ModelId, int ProductionYear, DateOnly? ProductionDate, decimal Fare, int[] ForwardStops, int[] ReverseStops);

public sealed class FleetService(IDbContextFactory<MinibusDbContext> factory)
{
    public async Task<IReadOnlyList<ReferenceRow>> ListAsync(ReferenceKind kind)
    {
        await using var db = await factory.CreateDbContextAsync();
        return kind switch
        {
            ReferenceKind.Owner => await db.Set<Owner>().OrderBy(x => x.FullName)
                .Select(x => new ReferenceRow(x.Id, x.FullName, null, null, null, null)).ToListAsync(),
            ReferenceKind.Driver => await db.Set<Driver>().OrderBy(x => x.FullName)
                .Select(x => new ReferenceRow(x.Id, x.FullName, null, x.LicenseIssuedOn, null, null)).ToListAsync(),
            ReferenceKind.Manufacturer => await db.Set<Manufacturer>().OrderBy(x => x.Name)
                .Select(x => new ReferenceRow(x.Id, x.Name, x.Country, null, null, null)).ToListAsync(),
            ReferenceKind.Model => await db.Set<VehicleModel>().OrderBy(x => x.Name)
                .Select(x => new ReferenceRow(x.Id, x.Name, null, null, x.ManufacturerId, x.Manufacturer.Name)).ToListAsync(),
            ReferenceKind.Stop => await db.Set<Stop>().OrderBy(x => x.Name)
                .Select(x => new ReferenceRow(x.Id, x.Name, null, null, null, null)).ToListAsync(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    public async Task SaveReferenceAsync(ReferenceKind kind, ReferenceRow input)
    {
        var name = Required(input.Name, kind switch
        {
            ReferenceKind.Owner or ReferenceKind.Driver => 200,
            ReferenceKind.Stop => 160,
            _ => 120
        }, "Имя или название");

        await using var db = await factory.CreateDbContextAsync();
        switch (kind)
        {
            case ReferenceKind.Owner:
                var owner = await GetOrAddAsync(db, input.Id, () => new Owner { FullName = name });
                owner.FullName = name;
                break;
            case ReferenceKind.Driver:
                var date = input.LicenseDate ?? throw new ArgumentException("Укажите дату получения прав.");
                if (date > DateOnly.FromDateTime(DateTime.Today))
                    throw new ArgumentException("Дата получения прав должна быть не позже сегодняшней.");
                if (input.Id != 0 && await db.Trips.AnyAsync(x => x.DriverId == input.Id && x.ServiceDate <= date.AddYears(3)))
                    throw new ArgumentException("С этой датой получения прав водитель не допускается к одному из сохранённых рейсов.");
                var driver = await GetOrAddAsync(db, input.Id, () => new Driver { FullName = name });
                driver.FullName = name;
                driver.LicenseIssuedOn = date;
                break;
            case ReferenceKind.Manufacturer:
                var country = Required(input.Country, 100, "Страна");
                var manufacturer = await GetOrAddAsync(db, input.Id, () => new Manufacturer { Name = name, Country = country });
                manufacturer.Name = name;
                manufacturer.Country = country;
                break;
            case ReferenceKind.Model:
                var manufacturerId = input.ManufacturerId ?? throw new ArgumentException("Выберите производителя.");
                var model = await GetOrAddAsync(db, input.Id, () => new VehicleModel { Name = name });
                model.Name = name;
                model.ManufacturerId = manufacturerId;
                break;
            case ReferenceKind.Stop:
                var stop = await GetOrAddAsync(db, input.Id, () => new Stop { Name = name });
                stop.Name = name;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
        await db.SaveChangesAsync();
    }

    public async Task<MinibusCard> GetMinibusAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var minibus = await db.Minibuses.AsNoTracking().SingleAsync(x => x.Id == id);
        var routes = await db.Set<Route>().AsNoTracking().Include(x => x.Stops)
            .Where(x => x.MinibusId == id).ToListAsync();
        int[] Stops(Direction direction) => routes.Single(x => x.Direction == direction)
            .Stops.OrderBy(x => x.Position).Select(x => x.StopId).ToArray();

        return new(minibus.Id, minibus.Number, minibus.RouteNumber, minibus.OwnerId, minibus.DriverId,
            minibus.VehicleModelId, minibus.ProductionYear, minibus.ProducedOn, minibus.Fare,
            Stops(Direction.Forward), Stops(Direction.Reverse));
    }

    public async Task SaveMinibusAsync(MinibusCard input)
    {
        var number = Required(input.Number, 24, "Номер маршрутки");
        var routeNumber = Required(input.RouteNumber, 24, "Номер маршрута");
        if (input.OwnerId <= 0 || input.DriverId <= 0 || input.ModelId <= 0)
            throw new ArgumentException("Выберите владельца, водителя и марку.");
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (input.ProductionYear < 1 || input.ProductionYear > today.Year
            || input.ProductionDate is { } date && (date.Year != input.ProductionYear || date > today))
            throw new ArgumentException("Проверьте год и дату выпуска.");
        if (input.Fare is < 0 or >= 10000000000m || decimal.Round(input.Fare, 2) != input.Fare)
            throw new ArgumentException("Укажите тариф от 0 до 9 999 999 999,99 с точностью до копеек.");
        if (input.ForwardStops.Length != 10 || input.ReverseStops.Length != 10
            || input.ForwardStops.Concat(input.ReverseStops).Any(x => x <= 0))
            throw new ArgumentException("Выберите все десять остановок в каждом направлении.");

        await using var db = await factory.CreateDbContextAsync();
        var minibus = await GetOrAddAsync(db, input.Id, () => new Minibus { Number = number, RouteNumber = routeNumber });
        if (input.Id != 0 && minibus.ProducedOn != input.ProductionDate)
        {
            var trips = db.Trips.Where(x => x.Route.MinibusId == input.Id);
            var validThrough = input.ProductionDate?.AddYears(10);
            if (input.ProductionDate is null ? await trips.AnyAsync()
                : await trips.AnyAsync(x => x.ServiceDate < input.ProductionDate || x.ServiceDate > validThrough))
                throw new ArgumentException("С этой датой выпуска маршрутка не допускается к одному из сохранённых рейсов.");
        }

        minibus.Number = number;
        minibus.RouteNumber = routeNumber;
        minibus.OwnerId = input.OwnerId;
        minibus.DriverId = input.DriverId;
        minibus.VehicleModelId = input.ModelId;
        minibus.ProductionYear = input.ProductionYear;
        minibus.ProducedOn = input.ProductionDate;
        minibus.Fare = input.Fare;

        var routes = await db.Set<Route>().Include(x => x.Stops)
            .Where(x => x.MinibusId == input.Id).ToListAsync();

        SetStops(Direction.Forward, input.ForwardStops);
        SetStops(Direction.Reverse, input.ReverseStops);
        await db.SaveChangesAsync();

        void SetStops(Direction direction, int[] stops)
        {
            var route = routes.SingleOrDefault(x => x.Direction == direction);
            if (route is null)
            {
                route = new Route { Minibus = minibus, Direction = direction };
                db.Add(route);
            }

            for (short position = 1; position <= stops.Length; position++)
            {
                var routeStop = route.Stops.SingleOrDefault(x => x.Position == position);
                if (routeStop is null)
                    route.Stops.Add(new RouteStop { Position = position, StopId = stops[position - 1] });
                else
                    routeStop.StopId = stops[position - 1];
            }
        }
    }

    private static async Task<T> GetOrAddAsync<T>(MinibusDbContext db, int id, Func<T> create) where T : class
    {
        if (id != 0)
            return await db.Set<T>().FindAsync(id) ?? throw new ArgumentException("Запись уже удалена.");

        var entity = create();
        db.Add(entity);
        return entity;
    }

    private static string Required(string? value, int length, string field)
    {
        var result = value?.Trim() ?? "";
        if (result.Length == 0 || result.Length > length)
            throw new ArgumentException($"{field}: заполните поле, не более {length} символов.");
        return result;
    }
}
