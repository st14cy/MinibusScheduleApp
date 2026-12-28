using Microsoft.EntityFrameworkCore;
using Npgsql;
using MinibusScheduleApp.Desktop.Data;

namespace MinibusScheduleApp.Desktop.Infrastructure;

internal static class DatabaseError
{
    public const string MissingSchema = "Таблицы приложения не найдены. Выполните database/schema.sql в выбранной базе.";

    public static string Message(Exception exception)
    {
        if (exception is DatabaseConnectionMissingException)
            return "Подключение к PostgreSQL не настроено. Перезапустите приложение и заполните окно подключения.";

        var error = exception as PostgresException ?? (exception as DbUpdateException)?.InnerException as PostgresException;
        return error?.ConstraintName switch
        {
            "ck_trip_minibus_eligible" => "Уточните дату выпуска. На дату рейса маршрутка должна быть не старше 10 лет.",
            "ck_trip_driver_experience" => "На дату рейса стаж водителя должен быть больше трёх лет.",
            _ when error?.SqlState == PostgresErrorCodes.UniqueViolation => "Запись с таким номером или названием уже существует.",
            _ when error?.SqlState == PostgresErrorCodes.ForeignKeyViolation => "Связанная запись изменилась. Обновите список и повторите.",
            _ when error?.SqlState is PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification
                => "PostgreSQL отклонил вход. Проверьте пользователя и пароль.",
            _ when error?.SqlState == PostgresErrorCodes.InvalidCatalogName => "База данных с таким именем не найдена.",
            _ when error?.SqlState == PostgresErrorCodes.UndefinedTable => MissingSchema,
            _ when error?.SqlState == PostgresErrorCodes.InsufficientPrivilege => "У пользователя PostgreSQL нет прав на эту операцию.",
            _ when exception is NpgsqlException { IsTransient: true } => "Не удалось связаться с PostgreSQL. Проверьте адрес сервера и запущен ли PostgreSQL.",
            _ => "Операция в PostgreSQL не выполнена. Проверьте подключение и схему базы."
        };
    }
}
