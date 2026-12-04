using FluentAssertions;

namespace Day04.Tests;

public class EveryBellShould
{
    [Fact]
    public void Ring_DING_As_Its_Number_Is_Strictly_Greater_Than_The_Previous_One()
        => SleighBells.Ring(10)
            .Should()
            .HaveCount(10)
            .And.AllSatisfy(sound => sound.Should().StartWith("DING"));
}