using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;

namespace Day03.Tests;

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