using Microsoft.EntityFrameworkCore;

namespace MinibusScheduleApp.Desktop.Data;

internal sealed class PostgresContextFactory(string? connectionString) : IDbContextFactory<MinibusDbContext>
{
    private readonly bool configured = !string.IsNullOrWhiteSpace(connectionString);
    private readonly DbContextOptions<MinibusDbContext> options = new DbContextOptionsBuilder<MinibusDbContext>()
        .UseNpgsql(connectionString)
        .Options;

    public MinibusDbContext CreateDbContext() =>
        configured ? new MinibusDbContext(options) : throw new DatabaseConnectionMissingException();
}
