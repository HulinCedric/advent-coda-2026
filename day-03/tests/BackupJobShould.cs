using System.Text.RegularExpressions;
using Cronos;
using FluentAssertions;

namespace Day03.Tests;

public class BackupJobShould
{
    private static readonly Week AWeek = new(Starting: new DateOnly(2026, 12, 3));

    private static CronJob TheBackupJob => CronJob.ReadFrom("backup.cron");

    [Fact]
    public void Run_Every_Day_At_6_AM()
        => TheBackupJob.RunsDuring(AWeek)
            .Should()
            .Equal(AWeek.EveryDayAt(new TimeOnly(6, 0)));
}

internal sealed partial class CronJob(CronExpression schedule)
{
    private const int ScheduleFields = 5;

    public static CronJob ReadFrom(string crontab)
        => Parse(File.ReadLines(crontab).Select(line => line.Trim()).Single(IsAJob));

    public IEnumerable<DateTime> RunsDuring(Week week)
        => schedule.GetOccurrences(week.Start, week.End);

    private static CronJob Parse(string job)
        => new(CronExpression.Parse(ScheduleOf(job)));

    private static string ScheduleOf(string job)
        => string.Join(' ', job.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries).Take(ScheduleFields));

    private static bool IsAJob(string line)
        => line.Length > 0 && !line.StartsWith('#') && !EnvironmentSetting().IsMatch(line);

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*\s*=")]
    private static partial Regex EnvironmentSetting();
}

internal sealed record Week(DateOnly Starting)
{
    private const int Length = 7;

    public DateTime Start => InUtc(Starting, TimeOnly.MinValue);

    public DateTime End => InUtc(Starting.AddDays(Length), TimeOnly.MinValue);

    public IEnumerable<DateTime> EveryDayAt(TimeOnly time)
        => Enumerable.Range(0, Length).Select(offset => InUtc(Starting.AddDays(offset), time));

    private static DateTime InUtc(DateOnly day, TimeOnly time)
        => day.ToDateTime(time, DateTimeKind.Utc);
}