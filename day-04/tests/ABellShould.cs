using FluentAssertions;

namespace Day04.Tests;

public class ABellShould
{
    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    public void Ring_DONG_When_Its_Number_Is_Even(int bell)
        => SleighBells.Ring(bell).Last()
            .Should()
            .Contain("DONG");

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(9)]
    public void Not_Ring_DONG_When_Its_Number_Is_Odd(int bell)
        => SleighBells.Ring(bell).Last()
            .Should()
            .NotContain("DONG");
}