using FluentAssertions;
using Soenneker.Cron.Builder;

namespace Day03.Tests;

public class BackupJobShould(RegistryServer server) : IClassFixture<RegistryServer>
{
    private static CronJob TheBackupJob => CronJob.ReadFrom("backup.cron");

    [Fact]
    public void Run_Every_Day_At_6_AM()
        => TheBackupJob.Entry
            .Should()
            .StartWith(new CronBuilder().Daily(hour: 6).Build());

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