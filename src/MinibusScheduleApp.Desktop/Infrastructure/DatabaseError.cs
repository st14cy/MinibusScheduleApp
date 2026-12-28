using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MinibusScheduleApp.Desktop.Infrastructure;

internal static class DatabaseError
{
    public static string Message(Exception exception)
    {
        var error = exception as SqliteException ?? (exception as DbUpdateException)?.InnerException as SqliteException;
        return error?.SqliteExtendedErrorCode switch
        {
            1555 or 2067 => "Запись с таким номером или названием уже существует.",
            787 => "Связанная запись изменилась. Обновите список и повторите.",
            _ when error?.SqliteErrorCode is 5 or 6 => "Файл базы занят. Повторите операцию.",
            _ when error?.SqliteErrorCode is 8 or 14 || exception is UnauthorizedAccessException
                => "Не удалось открыть локальную базу для записи. Проверьте доступ к файлу.",
            _ => "Операция в локальной базе данных не выполнена."
        };
    }
}
