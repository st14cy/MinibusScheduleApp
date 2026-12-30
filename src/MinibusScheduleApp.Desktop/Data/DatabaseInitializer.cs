using System.IO;
using Npgsql;

namespace MinibusScheduleApp.Desktop.Data;

public static class DatabaseInitializer
{
    public static void Initialize(string connectionString)
    {
        var settings = new NpgsqlConnectionStringBuilder(connectionString) { Pooling = false };
        if (string.IsNullOrWhiteSpace(settings.Database))
            throw new InvalidOperationException("В строке подключения укажите имя базы данных.");

        using var connection = new NpgsqlConnection(settings.ConnectionString);
        try
        {
            connection.Open();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.InvalidCatalogName)
        {
            CreateDatabase(settings);
            connection.Open();
        }

        using var transaction = connection.BeginTransaction();
        using var initializationLock = new NpgsqlCommand("SELECT pg_advisory_xact_lock(174801, 9)", connection, transaction);
        initializationLock.ExecuteNonQuery();
        using var check = new NpgsqlCommand("SELECT to_regclass('public.owners') IS NOT NULL", connection, transaction);
        if (check.ExecuteScalar() is not true)
            ExecuteSqlResource(connection, transaction, "schema.sql");

        ExecuteSqlResource(connection, transaction, "record_history.sql");
        ExecuteSqlResource(connection, transaction, "seed.sql");
        transaction.Commit();
    }

    private static void CreateDatabase(NpgsqlConnectionStringBuilder settings)
    {
        var maintenance = new NpgsqlConnectionStringBuilder(settings.ConnectionString) { Database = "postgres" };
        using var connection = new NpgsqlConnection(maintenance.ConnectionString);
        connection.Open();
        using var identifiers = new NpgsqlCommandBuilder();
        using var create = new NpgsqlCommand("CREATE DATABASE " + identifiers.QuoteIdentifier(settings.Database!), connection);
        try
        {
            create.ExecuteNonQuery();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.DuplicateDatabase
            || (exception.SqlState == PostgresErrorCodes.UniqueViolation && exception.ConstraintName == "pg_database_datname_index"))
        {
            // Другой экземпляр приложения уже создал эту базу.
        }
    }

    private static void ExecuteSqlResource(NpgsqlConnection connection, NpgsqlTransaction transaction, string fileName)
    {
        using var script = typeof(DatabaseInitializer).Assembly.GetManifestResourceStream($"MinibusScheduleApp.{fileName}")
            ?? throw new InvalidOperationException($"Файл {fileName} не найден в приложении.");
        using var reader = new StreamReader(script);
        using var command = new NpgsqlCommand(reader.ReadToEnd(), connection, transaction);
        command.ExecuteNonQuery();
    }
}
