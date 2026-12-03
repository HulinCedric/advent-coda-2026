using System.Text;
using System.Text.RegularExpressions;
using Cronos;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using FluentAssertions;

namespace Day03.Tests;

public class BackupJobShould(RegistryServer server) : IClassFixture<RegistryServer>
{
    private static readonly Week AWeek = new(Starting: new DateOnly(2026, 12, 3));

    private static CronJob TheBackupJob => CronJob.ReadFrom("backup.cron");

    [Fact]
    public void Run_Every_Day_At_6_AM()
        => TheBackupJob.RunsDuring(AWeek)
            .Should()
            .Equal(AWeek.EveryDayAt(new TimeOnly(6, 0)));

    [Fact]
    public async Task Launch_The_Backup_Script()
    {
        var backups = await server.Container.ExecAsync(
            ["sh", "-c", "ls /opt/registry/santa/backups"],
            TestContext.Current.CancellationToken);

        backups.Stdout.Should().MatchRegex(@"^children_db_backup_.*\.sql\s*$");
    }
}

public sealed class RegistryServer : IAsyncLifetime
{
    private static readonly DateTime JustBefore6AmUtc = new(2026, 12, 24, 5, 59, 52, DateTimeKind.Utc);
    private static readonly DateTime OnceTheBackupIsDone = new(2026, 12, 24, 6, 0, 8, DateTimeKind.Utc);

    private readonly IFutureDockerImage image = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(Path.Combine(AppContext.BaseDirectory, "server"))
        .Build();

    private IContainer? container;

    public IContainer Container => container ?? throw new InvalidOperationException("The server is not started.");

    public async ValueTask InitializeAsync()
    {
        await image.CreateAsync();

        var clockOffset = (long)(JustBefore6AmUtc - DateTime.UtcNow).TotalSeconds;
        var backupDoneAt = DateTime.UtcNow + (OnceTheBackupIsDone - JustBefore6AmUtc);

        container = new ContainerBuilder(image)
            .WithResourceMapping(FilePath.Of("backup.sh"), DirectoryPath.Of("/opt/registry"), fileMode: Unix.FileMode755)
            .WithResourceMapping(FilePath.Of("backup.cron"), DirectoryPath.Of("/tmp"))
            .WithResourceMapping(Encoding.UTF8.GetBytes(clockOffset.ToString("+0;-0", System.Globalization.CultureInfo.InvariantCulture)), FilePath.Of("/etc/faketimerc"))
            .WithResourceMapping(Encoding.UTF8.GetBytes("/usr/lib64/libfaketime.so.1"), FilePath.Of("/etc/ld.so.preload"))
            .Build();
        await container.StartAsync();

        await Task.Delay(backupDoneAt - DateTime.UtcNow);
    }

    public async ValueTask DisposeAsync()
    {
        if (container is not null)
            await container.DisposeAsync();
        await image.DisposeAsync();
    }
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