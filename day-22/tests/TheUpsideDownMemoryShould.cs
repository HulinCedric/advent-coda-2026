namespace Day22.Tests;

public class TheUpsideDownMemoryShould
{
    [Fact]
    public void Sum_to_955444()
        => MemoryInterpreter.Sum(File.ReadAllLines("memory")).Should().Be(955444);
}