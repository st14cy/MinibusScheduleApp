using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MinibusScheduleApp.Desktop.Data;

public sealed class SqliteContextFactory : IDbContextFactory<MinibusDbContext>
{
    private readonly string connectionString;
    private readonly DbContextOptions<MinibusDbContext> options;

    public SqliteContextFactory(string databasePath)
    {
        var fullPath = Path.GetFullPath(databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            ForeignKeys = true
        }.ConnectionString;
        options = new DbContextOptionsBuilder<MinibusDbContext>().UseSqlite(connectionString).Options;
    }

    public MinibusDbContext CreateDbContext() => new(options);

    public void Initialize()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version";
        if (Convert.ToInt64(command.ExecuteScalar()) == 0)
        {
            using var stream = typeof(SqliteContextFactory).Assembly.GetManifestResourceStream("MinibusScheduleApp.schema.sql")
                ?? throw new InvalidOperationException("Схема базы не найдена в приложении.");
            using var reader = new StreamReader(stream);
            command.CommandText = reader.ReadToEnd();
            command.ExecuteNonQuery();
            command.CommandText = "PRAGMA user_version = 1";
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }
}
