using System.Globalization;

namespace Workshop;

public static class TimeFormatter
{
    private const string LogTimeFormat = "HH:mm:ss";

    public static string FormatTime(this DateTimeOffset timestamp)
        => timestamp.ToString(LogTimeFormat, CultureInfo.InvariantCulture);
}