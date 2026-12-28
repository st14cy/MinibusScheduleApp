using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinibusScheduleApp.Desktop.Data;

namespace MinibusScheduleApp.Desktop;

public partial class App : System.Windows.Application
{
    internal static string? ConnectionString => Environment.GetEnvironmentVariable("MINIBUS_DB_CONNECTION");
    private ServiceProvider? services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        services = new ServiceCollection()
            .AddDbContextFactory<MinibusDbContext>(options => options.UseNpgsql(ConnectionString))
            .AddSingleton<ScheduleReader>()
            .AddSingleton<FleetService>()
            .AddSingleton<TripService>()
            .AddSingleton<ReportService>()
            .AddSingleton<ScheduleViewModel>()
            .AddSingleton<CatalogViewModel>()
            .AddSingleton<ReportViewModel>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<MainWindow>()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        MainWindow = services.GetRequiredService<MainWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
