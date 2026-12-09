using FluentAssertions;
using Day09.Sequences;

namespace Day09.Tests;

public class ATemperatureSequenceShould
{
    [Theory]
    [InlineData(-12, -12, -12)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -5, -5)]
    [InlineData(-8, -8, -8)]
    public void Be_DORMANT_when_constant_and_not_positive(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<DormantSequence>();
    }

    [Theory]
    [InlineData(6, 6, 6)]
    [InlineData(10, 10, 10)]
    [InlineData(3, 3, 3)]
    [InlineData(15, 15, 15)]
    [InlineData(8, 8, 8)]
    [InlineData(1, 1, 1)]
    public void Be_STABLE_when_constant_and_positive(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<StableSequence>();
    }

    [Theory]
    [InlineData(4, 2, 0)]
    [InlineData(0, -3, -6)]
    [InlineData(8, 2, 10)]
    [InlineData(-2, -5, -2)]
    [InlineData(1, 1, 5)]
    [InlineData(1, 5, 5)]
    [InlineData(6, 3, 1)]
    public void Be_STABLE_by_default_when_no_rule_applies(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<StableSequence>();
    }

    [Theory]
    [InlineData(-12, -8, -4)]
    [InlineData(-6, -3, 0)]
    [InlineData(-3, 0, 3)]
    [InlineData(1, 3, 5)]
    [InlineData(-4, -2, 1)]
    [InlineData(-4, 0, 6)]
    public void Be_RÉVEIL_when_rising_with_a_delta_of_at_most_10(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<AwakeningSequence>();
    }

    [Theory]
    [InlineData(-4, 0, 8)]
    [InlineData(-10, 0, 5)]
    [InlineData(5, 10, 20)]
    [InlineData(-8, -2, 5)]
    [InlineData(0, 5, 11)]
    public void Be_OUVERTURE_when_rising_with_a_delta_above_10(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<OpeningSequence>();
    }

    [Theory]
    [InlineData(6, 0, -6)]
    [InlineData(9, 5, -1)]
    [InlineData(10, 5, 0)]
    [InlineData(7, 2, -5)]
    [InlineData(12, 6, -2)]
    [InlineData(6, 10, 0)]
    public void Be_DANGER_on_a_sharp_drop_from_a_positive_first_temperature(params int[] temperatures)
    {
        // When
        var sequence = TemperatureSequence.Interpret(temperatures);

        // Then
        sequence.Should().BeOfType<DangerSequence>();
    }
}