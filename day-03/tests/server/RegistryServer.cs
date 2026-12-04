using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;

namespace Day03.Tests;

public sealed class RegistryServer : IAsyncLifetime
{
    private const string RegistryDirectory = "/opt/registry";
    private const string TimeZoneOtherThanUtc = "Europe/Paris";
    private const string InstalledCronJob = "/etc/cron.d/santa-registry-backup";

    private static readonly DateTime JustBefore6AmUtc = new(2026, 12, 24, 5, 59, 52, DateTimeKind.Utc);
    private static readonly DateTime OnceTheBackupIsDone = new(2026, 12, 24, 6, 0, 8, DateTimeKind.Utc);

    private readonly IFutureDockerImage linuxWithCron = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(Path.Combine(AppContext.BaseDirectory, "server"))
        .Build();

    private IContainer server = null!;

    public async Task<IReadOnlyList<string>> Backups()
    {
        var listing = await server.ExecAsync(["ls", $"{RegistryDirectory}/santa/backups"]);
        return listing.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    public async Task<CronJob> InstalledBackupJob()
    {
        var crontab = await server.ExecAsync(["cat", InstalledCronJob]);
        return CronJob.ReadFrom(crontab.Stdout);
    }

    public async Task<string> BackupLog()
    {
        var log = await server.ExecAsync(["cat", $"{RegistryDirectory}/backup.log"]);
        return log.Stdout;
    }

    public async ValueTask InitializeAsync()
    {
        await linuxWithCron.CreateAsync();

        server = new ContainerBuilder(linuxWithCron)
            .WithEnvironment("TZ", TimeZoneOtherThanUtc)
            .WithResourceMapping(FilePath.Of("backup.sh"), DirectoryPath.Of(RegistryDirectory), fileMode: Unix.FileMode755)
            .WithResourceMapping(FilePath.Of("install-backup.sh"), DirectoryPath.Of(RegistryDirectory), fileMode: Unix.FileMode755)
            .WithResourceMapping(ServerClock.FakeTimeForEveryProcess, FilePath.Of("/etc/ld.so.preload"))
            .Build();
        await server.StartAsync();

        var clock = ServerClock.StartingAt(JustBefore6AmUtc);
        await server.CopyAsync(clock.FakeTimeSettings, "/etc/faketimerc");
        await server.ExecAsync(["sh", "-c", $"{RegistryDirectory}/install-backup.sh && crond"]);

        await clock.WaitUntil(OnceTheBackupIsDone);
    }

    public async ValueTask DisposeAsync()
    {
        if (server is not null)
            await server.DisposeAsync();
        await linuxWithCron.DisposeAsync();
    }
}