using System.Text.RegularExpressions;
using Cronos;
using FluentAssertions;

namespace Day03.Tests;

public class BackupJobShould
{
    [Fact]
    public void Run_Every_Day_At_6_AM()
    {
        var jobLine = File.ReadLines("backup.cron")
            .Select(line => line.Trim())
            .Single(line => line.Length > 0
                            && !line.StartsWith('#')
                            && !Regex.IsMatch(line, @"^[A-Za-z_][A-Za-z0-9_]*\s*="));
        var schedule = string.Join(' ', jobLine.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries).Take(5));

        var runs = CronExpression.Parse(schedule).GetOccurrences(
            new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc));

        runs.Should().Equal(
            new DateTime(2026, 12, 3, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 4, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 5, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 6, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 7, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 8, 6, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 9, 6, 0, 0, DateTimeKind.Utc));
    }
}