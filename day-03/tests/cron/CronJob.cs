namespace Day03.Tests;

internal sealed record CronJob(string Entry)
{
    public static CronJob ReadFrom(string crontab)
        => new(File.ReadLines(crontab).Last());
}