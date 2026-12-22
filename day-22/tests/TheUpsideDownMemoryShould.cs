namespace Day22.Tests;

public class TheUpsideDownMemoryShould
{
    [Fact]
    public void Sum_to_955444()
        => Memory.Interpret(File.ReadAllLines("memory")).Sum().Should().Be(955444);
}