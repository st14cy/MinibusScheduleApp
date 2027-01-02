using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MinibusScheduleApp.Desktop.Infrastructure;

internal static class DatabaseError
{
    public static string Message(Exception exception)
    {
        var error = exception as SqlException ?? (exception as DbUpdateException)?.InnerException as SqlException;
        return error?.Number switch
        {
            50001 => "Уточните дату выпуска, так как на дату рейса маршрутка должна быть не старше 10 лет",
            50002 => "На дату рейса стаж водителя должен быть больше трёх лет",
            2601 or 2627 when error.Message.Contains("ux_trips_service_date_number_active", StringComparison.OrdinalIgnoreCase)
                => "На эту дату уже есть рейс с таким номером",
            2601 or 2627 => "Запись с таким номером или названием уже существует",
            547 => "Проверьте связанные записи и допустимые значения",
            18456 => "Проверьте параметры входа в SQL Server",
            4060 => "SQL Server не удалось открыть указанную базу",
            207 or 208 => "Проверьте, что в выбранной базе есть таблицы приложения и все их поля",
            229 => "У пользователя SQL Server нет прав на эту операцию",
            _ when exception is ArgumentException => "Проверьте строку подключения SQL Server",
            _ => "Проверьте подключение к SQL Server и схему базы"
        };
    }
}
