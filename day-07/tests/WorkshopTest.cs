namespace Workshop.Tests;

public class WorkshopTest
{
    private const string Tiko = "Tiko";
    private const string Luma = "Luma";
    private const string Brum = "Brum";

    private readonly Workshop _workshop = new();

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
    public Task Discover_timeline()
    {
        _workshop.Login(Tiko);
        _workshop.Assemble(Tiko, 1, "train");
        _workshop.Login(Luma);
        _workshop.PackageToys(Luma, 3, "poupées");
        _workshop.Login(Brum);
        _workshop.Repair(Brum, "traîneau");
        _workshop.Logout(Tiko);


        // Reveal :
        // Timestamp: 2026-12-07 09:51:08.217572 Local,
        // Timestamp: 2026-12-07 08:51:08.217572 Utc,
        return Verify(_workshop.Events).DontScrubDateTimes();
    }
}