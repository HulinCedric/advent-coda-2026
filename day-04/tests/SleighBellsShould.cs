namespace Day04.Tests;

public class SleighBellsShould
{
    [Fact]
    public async Task Ring_The_10000_Recorded_Sounds()
        => await Verify(string.Join('\n', SleighBells.Ring(10_000)));
}