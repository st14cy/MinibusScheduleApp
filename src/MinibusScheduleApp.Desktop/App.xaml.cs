using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.ViewModels;
using MinibusScheduleApp.Desktop.Views;

namespace MinibusScheduleApp.Desktop;

public partial class App : System.Windows.Application
{
    private readonly FileLogger logger = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MinibusScheduleApp", "logs", "application.log"));
    private ServiceProvider? services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) => logger.LogError("Необработанная ошибка интерфейса", args.Exception);

        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        string connectionString;
        try
        {
            connectionString = ReadConnectionString(settingsPath);
            DatabaseInitializer.Initialize(connectionString);
        }
        catch (Exception exception)
        {
            logger.LogError("Запуск приложения", exception);
            var message = exception is InvalidOperationException ? exception.Message : DatabaseError.Message(exception);
            MessageBox.Show($"{message}\n\nФайл настроек: {settingsPath}", "Подключение к PostgreSQL",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        services = new ServiceCollection()
            .AddSingleton(logger)
            .AddDbContextFactory<MinibusDbContext>(options => options.UseNpgsql(connectionString))
            .AddSingleton<IScheduleReader, ScheduleReader>()
            .AddSingleton<IFleetService, FleetService>()
            .AddSingleton<ITripService, TripService>()
            .AddSingleton<IReportService, ReportService>()
            .AddSingleton<ScheduleViewModel>()
            .AddSingleton<CatalogViewModel>()
            .AddSingleton<ReportViewModel>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<MainWindow>()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        MainWindow = services.GetRequiredService<MainWindow>();
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        MainWindow.Show();
    }

    private static string ReadConnectionString(string settingsPath)
    {
        if (!File.Exists(settingsPath))
            throw new InvalidOperationException("Файл appsettings.json не найден рядом с приложением.");

        try
        {
            using var settings = JsonDocument.Parse(File.ReadAllText(settingsPath));
            if (settings.RootElement.ValueKind == JsonValueKind.Object
                && settings.RootElement.TryGetProperty("ConnectionStrings", out var strings)
                && strings.ValueKind == JsonValueKind.Object
                && strings.TryGetProperty("MinibusSchedule", out var value)
                && value.ValueKind == JsonValueKind.String
                && value.GetString() is { } connectionString
                && !string.IsNullOrWhiteSpace(connectionString))
                return connectionString;
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("Проверьте синтаксис файла appsettings.json.", exception);
        }

        throw new InvalidOperationException("Заполните ConnectionStrings.MinibusSchedule в appsettings.json.");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
