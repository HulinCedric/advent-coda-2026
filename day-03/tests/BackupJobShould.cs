using System.Globalization;
using System.Security.Cryptography;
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
        => (await server.Backups())
            .Should()
            .ContainSingle(backup => backup.StartsWith("children_db_backup_", StringComparison.Ordinal));

    [Fact]
    public async Task Write_Its_Logs_To_Backup_Log()
        => (await server.BackupLog())
            .Should()
            .Contain("Sauvegarde terminée avec succès");

    [Fact]
    public async Task Run_At_6_AM_UTC_Even_On_A_Server_In_Another_Time_Zone()
        => (await server.Backups())
            .Should()
            .ContainSingle(backup => backup.Contains("_2026-12-24_06-00-", StringComparison.Ordinal));
}

public class BackupScriptShould
{
    private const string FingerprintAsDelivered = "f708261765d34bbfeb37b4187d9dfcb098b4df953e1ce0cdfe3a1b0760ade719";

    [Fact]
    public void Remain_As_Delivered()
        => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes("backup.sh")))
            .Should()
            .Be(FingerprintAsDelivered);
}

public sealed class RegistryServer : IAsyncLifetime
{
    private const string RegistryDirectory = "/opt/registry";
    private const string TimeZoneOtherThanUtc = "Europe/Paris";

    private static readonly DateTime JustBefore6AmUtc = new(2026, 12, 24, 5, 59, 52, DateTimeKind.Utc);
    private static readonly DateTime OnceTheBackupIsDone = new(2026, 12, 24, 6, 0, 8, DateTimeKind.Utc);

    private readonly IFutureDockerImage linuxWithCron = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(Path.Combine(AppContext.BaseDirectory, "server"))
        .Build();

    private IContainer? server;

    private IContainer Running => server ?? throw new InvalidOperationException("The registry server is not started.");

    public async Task<IReadOnlyList<string>> Backups()
    {
        var listing = await Running.ExecAsync(["ls", $"{RegistryDirectory}/santa/backups"]);
        return listing.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    public async Task<string> BackupLog()
    {
        var log = await Running.ExecAsync(["cat", $"{RegistryDirectory}/backup.log"]);
        return log.Stdout;
    }

    public async ValueTask InitializeAsync()
    {
        await linuxWithCron.CreateAsync();

        var clock = ServerClock.StartingAt(JustBefore6AmUtc);
        server = new ContainerBuilder(linuxWithCron)
            .WithEnvironment("TZ", TimeZoneOtherThanUtc)
            .WithResourceMapping(FilePath.Of("backup.sh"), DirectoryPath.Of(RegistryDirectory), fileMode: Unix.FileMode755)
            .WithResourceMapping(FilePath.Of("backup.cron"), DirectoryPath.Of("/tmp"))
            .WithResourceMapping(clock.FakeTimeSettings, FilePath.Of("/etc/faketimerc"))
            .WithResourceMapping(ServerClock.FakeTimeForEveryProcess, FilePath.Of("/etc/ld.so.preload"))
            .Build();
        await server.StartAsync();

        await clock.WaitUntil(OnceTheBackupIsDone);
    }

    public async ValueTask DisposeAsync()
    {
        if (server is not null)
            await server.DisposeAsync();
        await linuxWithCron.DisposeAsync();
    }
}

internal sealed class ServerClock
{
    private readonly DateTime start;
    private readonly DateTime realStart = DateTime.UtcNow;

    private ServerClock(DateTime start) => this.start = start;

    public static byte[] FakeTimeForEveryProcess => Encoding.UTF8.GetBytes("/usr/lib64/libfaketime.so.1");

    public byte[] FakeTimeSettings
        => Encoding.UTF8.GetBytes(((long)(start - realStart).TotalSeconds).ToString("+0;-0", CultureInfo.InvariantCulture));

    private DateTime Now => start + (DateTime.UtcNow - realStart);

    public static ServerClock StartingAt(DateTime start) => new(start);

    public Task WaitUntil(DateTime moment) => Task.Delay(moment - Now);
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