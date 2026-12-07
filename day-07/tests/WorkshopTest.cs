using FluentAssertions;

namespace Workshop.Tests;

public class WorkshopTest
{
    private const string Tiko = "Tiko";
    private const string Luma = "Luma";
    private const string Brum = "Brum";

    private readonly Workshop _workshop = new(new ParisTimeProvider());

    [Fact]
    public void Timeline_should_contain_all_business_events()
    {
        _workshop.Login(Tiko);
        _workshop.Assemble(Tiko, 1, "train");
        _workshop.Login(Luma);
        _workshop.PackageToys(Luma, 3, "poupées");
        _workshop.Login(Brum);
        _workshop.Repair(Brum, "traîneau");
        _workshop.Logout(Tiko);

        Assert.Equal(7, _workshop.Events.Count);
    }

    [Fact]
    public void Timeline_should_be_readable_for_humans()
    {
        _workshop.Login(Tiko);
        _workshop.Assemble(Tiko, 1, "train");
        _workshop.Logout(Tiko);

        var lines = _workshop.Events
            .Select(e => e.ToString())
            .ToList();

        Assert.Contains("Tiko s’est connecté", lines[0]);
        Assert.Contains("Tiko a assemblé 1 train", lines[1]);
        Assert.Contains("Tiko s’est déconnecté", lines[2]);
    }

    [Fact]
    public void Timeline_should_keep_events_in_chronological_order()
    {
        _workshop.Login(Tiko);
        _workshop.Assemble(Tiko, 1, "train");
        _workshop.Login(Luma);
        _workshop.PackageToys(Luma, 3, "poupées");
        _workshop.Login(Brum);
        _workshop.Repair(Brum, "traîneau");
        _workshop.Logout(Tiko);

        _workshop.Events.Should().BeInAscendingOrder(@event => @event.Timestamp);
    }

    [Fact]
    public void Timeline_should_print_events_at_the_workshop_local_time()
    {
        var nineAmUtc = new DateTimeOffset(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);
        var workshop = new Workshop(new StoppedParisTimeProvider(nineAmUtc));

        workshop.Login(Tiko);
        workshop.Logout(Tiko);

        workshop.Events
            .Select(@event => @event.ToString())
            .Should()
            .Equal("[10:00:00] Tiko s’est connecté", "[10:00:00] Tiko s’est déconnecté");
    }
}

file class ParisTimeProvider : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone { get; } =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");
}

file sealed class StoppedParisTimeProvider(DateTimeOffset utcNow) : ParisTimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}