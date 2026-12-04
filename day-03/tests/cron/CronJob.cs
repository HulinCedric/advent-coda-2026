namespace Day03.Tests;

public sealed record CronJob(string Entry)
{
    public static CronJob ReadFrom(string crontab)
        => new(crontab.Split('\n', StringSplitOptions.RemoveEmptyEntries).Last());
}