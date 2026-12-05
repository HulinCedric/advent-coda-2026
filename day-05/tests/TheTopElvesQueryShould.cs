using Day05.Infrastructure;

namespace Day05.Tests;

public class TheTopElvesQueryShould
{
    private readonly WorkshopsQuery _workshops = new("Data Source=workshops.db;Mode=ReadOnly");

    [Fact]
    public async Task Return_The_3_Best_Elves_Of_Each_Workshop()
        => await Verify(await _workshops.TopElvesOfEachWorkshop()).DontScrubDateTimes();
}