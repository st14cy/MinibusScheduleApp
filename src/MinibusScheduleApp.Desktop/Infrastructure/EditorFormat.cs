using System.Globalization;

namespace MinibusScheduleApp.Desktop.Infrastructure;

internal static class EditorFormat
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    public static string DateTimeText(DateTime? date) => date?.ToString("dd.MM.yyyy HH:mm", Culture) ?? "";

    public static bool TryDateTime(string text, out DateTime date) =>
        DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy HH:mm", Culture, DateTimeStyles.None, out date);
}
