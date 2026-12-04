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

    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    public void Ring_CLANG_When_Its_Number_Is_A_Multiple_Of_4(int bell)
        => SleighBells.Ring(bell).Last()
            .Should()
            .Contain("CLANG");

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(10)]
    public void Not_Ring_CLANG_When_Its_Number_Is_Not_A_Multiple_Of_4(int bell)
        => SleighBells.Ring(bell).Last()
            .Should()
            .NotContain("CLANG");

    [Theory]
    [InlineData(2, "DING-DONG")]
    [InlineData(4, "DING-DONG-CLANG")]
    public void Join_Its_Sounds_With_A_Dash_In_The_DING_DONG_CLANG_Order(int bell, string sound)
        => SleighBells.Ring(bell).Last()
            .Should()
            .Be(sound);
}