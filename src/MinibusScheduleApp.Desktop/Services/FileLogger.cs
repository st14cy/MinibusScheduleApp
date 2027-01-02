using System.Diagnostics;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MinibusScheduleApp.Desktop.Services;

public sealed class FileLogger(string path)
{
    private readonly object sync = new();

    public void LogError(string operation, Exception exception)
    {
        var entry = new StringBuilder().AppendLine($"[{DateTimeOffset.Now:O}] {operation}");
        for (Exception? error = exception; error is not null; error = error.InnerException)
        {
            entry.AppendLine(error.GetType().FullName);
            if (error is SqlException sql)
                entry.AppendLine($"SQL Server: {sql.Number}");
            entry.AppendLine(error.StackTrace);
        }

        lock (sync)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
                File.AppendAllText(path, entry.AppendLine().ToString());
            }
            catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
            {
                Trace.TraceError("Не удалось записать журнал ({0}).", failure.GetType().Name);
            }
        }
    }
}
