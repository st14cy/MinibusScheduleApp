using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinibusScheduleApp.Desktop.Data;
using MinibusScheduleApp.Desktop.Services;
using MinibusScheduleApp.Desktop.Services.Interfaces;
using MinibusScheduleApp.Desktop.ViewModels;
using MinibusScheduleApp.Desktop.Views;

namespace MinibusScheduleApp.Desktop;

public partial class App : System.Windows.Application
{
    private ServiceProvider? services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var connectionString = Environment.GetEnvironmentVariable("MINIBUS_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var connectionWindow = new ConnectionWindow();
            if (connectionWindow.ShowDialog() == true)
                connectionString = connectionWindow.ConnectionString;
        }

        services = new ServiceCollection()
            .AddSingleton<IDbContextFactory<MinibusDbContext>>(new PostgresContextFactory(connectionString))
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

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
