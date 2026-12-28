using System.Windows;
using MinibusScheduleApp.Desktop.Infrastructure;
using Npgsql;

namespace MinibusScheduleApp.Desktop.Views;

public partial class ConnectionWindow : Window
{
    public ConnectionWindow()
    {
        InitializeComponent();
    }

    public string? ConnectionString { get; private set; }

    private async void Connect(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Server.Text) || string.IsNullOrWhiteSpace(DatabaseName.Text)
            || string.IsNullOrWhiteSpace(UserName.Text))
        {
            Status.Text = "Укажите сервер, базу данных и пользователя.";
            return;
        }

        if (!int.TryParse(Port.Text, out var port) || port is < 1 or > 65535)
        {
            Status.Text = "Укажите номер порта от 1 до 65535.";
            return;
        }

        ConnectButton.IsEnabled = false;
        Status.Text = "Проверка подключения…";
        try
        {
            var settings = new NpgsqlConnectionStringBuilder
            {
                Host = Server.Text.Trim(),
                Port = port,
                Database = DatabaseName.Text.Trim(),
                Username = UserName.Text.Trim(),
                Password = Password.Password,
                Timeout = 5
            };
            await using var connection = new NpgsqlConnection(settings.ConnectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand("SELECT to_regclass('owners') IS NOT NULL", connection);
            if (await command.ExecuteScalarAsync() is not true)
            {
                Status.Text = DatabaseError.MissingSchema;
                return;
            }

            if (IsLoaded)
            {
                ConnectionString = settings.ConnectionString;
                DialogResult = true;
            }
        }
        catch (NpgsqlException exception)
        {
            Status.Text = DatabaseError.Message(exception);
        }
        catch (ArgumentException)
        {
            Status.Text = "Проверьте параметры подключения.";
        }
        finally
        {
            ConnectButton.IsEnabled = true;
        }
    }
}
