using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Npgsql;

namespace MinibusScheduleApp.Desktop.Data;

public sealed class LocalPostgres(string folder)
{
    private const string DatabaseName = "minibus_schedule";
    private const string UserName = "minibus_app";

    public string Initialize()
    {
        using var mutex = new Mutex(false, @"Local\MinibusScheduleApp.Postgres");
        try
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(60)))
                throw new InvalidOperationException("Локальная база ещё запускается. Откройте приложение повторно.");
        }
        catch (AbandonedMutexException)
        {
            // Предыдущий запуск завершился. Проверяем состояние каталога и сервера заново.
        }

        try
        {
            return OpenLocalDatabase();
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private string OpenLocalDatabase()
    {
        var bin = FindPostgresBin();
        var data = Path.Combine(folder, "data");
        var passwordFile = Path.Combine(folder, "password");
        var portFile = Path.Combine(folder, "port");
        var log = Path.Combine(folder, "postgres.log");
        Directory.CreateDirectory(folder);

        if (!File.Exists(Path.Combine(data, "PG_VERSION")))
        {
            if (!File.Exists(passwordFile))
                File.WriteAllText(passwordFile, Convert.ToHexString(RandomNumberGenerator.GetBytes(24)));

            Run(Path.Combine(bin, "initdb.exe"), folder, true, "-D", data, "-U", UserName,
                "--auth=scram-sha-256", "--encoding=UTF8", "--locale=C", "--pwfile=" + passwordFile);
        }

        if (!File.Exists(passwordFile))
            throw new InvalidOperationException("Файл пароля локальной базы не найден. Восстановите его вместе с каталогом базы.");

        var pgCtl = Path.Combine(bin, "pg_ctl.exe");
        var status = RunProcess(pgCtl, folder, true, "status", "-D", data);
        int port;
        if (status.ExitCode == 0)
        {
            if (!int.TryParse(File.ReadAllText(portFile), NumberStyles.None, CultureInfo.InvariantCulture, out port))
                throw new InvalidOperationException("Не удалось определить порт запущенной локальной базы.");
        }
        else
        {
            port = FindFreePort();
            var portText = port.ToString(CultureInfo.InvariantCulture);
            File.WriteAllText(portFile, portText);
            Run(pgCtl, folder, false, "start", "-D", data, "-l", log,
                "-o", "-h 127.0.0.1 -p " + portText, "-w", "-t", "25");
        }

        var settings = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = port,
            Username = UserName,
            Password = File.ReadAllText(passwordFile).Trim(),
            Database = "postgres",
            Timeout = 5,
            Pooling = false
        };
        EnsureDatabase(settings);
        settings.Database = DatabaseName;
        EnsureSchemaAndData(settings);
        settings.Pooling = true;
        return settings.ConnectionString;
    }

    private static void EnsureDatabase(NpgsqlConnectionStringBuilder settings)
    {
        using var connection = new NpgsqlConnection(settings.ConnectionString);
        connection.Open();
        using var check = new NpgsqlCommand("SELECT EXISTS (SELECT FROM pg_database WHERE datname = @name)", connection);
        check.Parameters.AddWithValue("name", DatabaseName);
        if (check.ExecuteScalar() is true)
            return;

        using var create = new NpgsqlCommand("CREATE DATABASE minibus_schedule", connection);
        create.ExecuteNonQuery();
    }

    private static void EnsureSchemaAndData(NpgsqlConnectionStringBuilder settings)
    {
        using var connection = new NpgsqlConnection(settings.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var check = new NpgsqlCommand("SELECT to_regclass('public.owners') IS NOT NULL", connection, transaction);
        if (check.ExecuteScalar() is not true)
            ExecuteSqlResource(connection, transaction, "schema.sql");

        ExecuteSqlResource(connection, transaction, "seed.sql");
        transaction.Commit();
    }

    private static void ExecuteSqlResource(NpgsqlConnection connection, NpgsqlTransaction transaction, string fileName)
    {
        using var script = typeof(LocalPostgres).Assembly.GetManifestResourceStream($"MinibusScheduleApp.{fileName}")
            ?? throw new InvalidOperationException($"Файл {fileName} не найден в приложении.");
        using var reader = new StreamReader(script);
        using var command = new NpgsqlCommand(reader.ReadToEnd(), connection, transaction);
        command.ExecuteNonQuery();
    }

    private static string FindPostgresBin()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PostgreSQL");
        var installed = Directory.Exists(root)
            ? Directory.EnumerateDirectories(root)
                .OrderByDescending(path => int.TryParse(Path.GetFileName(path).Split('.')[0], out var version) ? version : 0)
                .Select(path => Path.Combine(path, "bin"))
            : Enumerable.Empty<string>();
        var path = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        return installed.Concat(path).FirstOrDefault(bin => File.Exists(Path.Combine(bin, "initdb.exe"))
            && File.Exists(Path.Combine(bin, "pg_ctl.exe")) && File.Exists(Path.Combine(bin, "postgres.exe")))
            ?? throw new InvalidOperationException("PostgreSQL не найден. Установите PostgreSQL или добавьте его папку bin в PATH.");
    }

    private static int FindFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
        finally
        {
            listener.Stop();
        }
    }

    private static void Run(string file, string folder, bool captureOutput, params string[] arguments)
    {
        var result = RunProcess(file, folder, captureOutput, arguments);
        if (result.ExitCode != 0)
            throw new InvalidOperationException(
                $"Не удалось выполнить {Path.GetFileName(file)} ({result.ExitCode}). {result.Output.Trim()}");
    }

    private static (int ExitCode, string Output) RunProcess(string file, string folder, bool captureOutput, params string[] arguments)
    {
        var info = new ProcessStartInfo(file)
        {
            WorkingDirectory = folder,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = captureOutput,
            RedirectStandardError = captureOutput
        };
        foreach (var argument in arguments)
            info.ArgumentList.Add(argument);

        using var process = Process.Start(info) ?? throw new InvalidOperationException($"Не удалось запустить {file}.");
        var output = captureOutput
            ? Task.WhenAll(process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync())
            : Task.FromResult(Array.Empty<string>());
        if (!process.WaitForExit(60000))
            throw new InvalidOperationException($"Истекло время ожидания {Path.GetFileName(file)}.");

        return (process.ExitCode, output.Wait(TimeSpan.FromSeconds(1)) ? string.Join("\n", output.Result) : "");
    }
}
