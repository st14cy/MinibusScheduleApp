using System.IO;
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
    private ServiceProvider? services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MinibusScheduleApp", "postgresql");
        string connectionString;
        try
        {
            connectionString = new LocalPostgres(folder).Initialize();
        }
        catch (Exception exception)
        {
            var message = exception is InvalidOperationException ? exception.Message : DatabaseError.Message(exception);
            MessageBox.Show($"{message}\n\nКаталог базы: {folder}", "Локальная база данных",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        services = new ServiceCollection()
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

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
