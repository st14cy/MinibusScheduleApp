using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MinibusScheduleApp.Desktop.Infrastructure;

internal static class DatabaseError
{
    public const string MissingSchema = "Выполните database/schema.sql в выбранной базе, чтобы создать таблицы приложения";

    public static string Message(Exception exception)
    {
        var error = exception as PostgresException ?? (exception as DbUpdateException)?.InnerException as PostgresException;
        return error?.ConstraintName switch
        {
            "ck_trip_minibus_eligible" => "Уточните дату выпуска, так как на дату рейса маршрутка должна быть не старше 10 лет",
            "ck_trip_driver_experience" => "На дату рейса стаж водителя должен быть больше трёх лет",
            "ux_trips_service_date_number_active" => "На эту дату уже есть рейс с таким номером",
            _ when error?.SqlState == PostgresErrorCodes.UniqueViolation => "Запись с таким номером или названием уже существует",
            _ when error?.SqlState == PostgresErrorCodes.ForeignKeyViolation => "Обновите список и повторите операцию, так как связанная запись изменилась",
            _ when error?.SqlState is PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification
                => "Проверьте пользователя и пароль, так как PostgreSQL отклонил вход",
            _ when error?.SqlState == PostgresErrorCodes.InvalidCatalogName => "База данных с таким именем не найдена",
            _ when error?.SqlState == PostgresErrorCodes.UndefinedTable => MissingSchema,
            _ when error?.SqlState == PostgresErrorCodes.InsufficientPrivilege => "У пользователя PostgreSQL нет прав на эту операцию",
            _ when exception is ArgumentException => "Проверьте строку подключения PostgreSQL",
            _ when exception is NpgsqlException { IsTransient: true } => "Проверьте адрес, порт и состояние сервера PostgreSQL",
            _ => "Проверьте подключение к PostgreSQL и схему базы"
        };
    }
}
