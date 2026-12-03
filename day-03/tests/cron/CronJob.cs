namespace Day03.Tests;

internal sealed record CronJob(string Schedule)
{
    private const int ScheduleFields = 5;

    public static CronJob ReadFrom(string crontab)
        => new(ScheduleOf(File.ReadLines(crontab).Last()));

    private static string ScheduleOf(string job)
        => string.Join(' ', job.Split(' ').Take(ScheduleFields));
}