using FluentAssertions;

namespace Day09.Tests;

public class ATemperatureSequenceShould
{
    [Theory]
    [InlineData(-12, -12, -12)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -5, -5)]
    [InlineData(-8, -8, -8)]
    public void Be_DORMANT_when_constant_at_or_below_zero(params int[] sequence)
    {
        // When
        var state = PortalDetector.StateOf(sequence);

        // Then
        state.Should().Be("DORMANT");
    }

    [Theory]
    [InlineData(6, 6, 6)]
    [InlineData(10, 10, 10)]
    [InlineData(3, 3, 3)]
    [InlineData(15, 15, 15)]
    [InlineData(8, 8, 8)]
    public void Be_STABLE_when_constant_above_zero(params int[] sequence)
    {
        // When
        var state = PortalDetector.StateOf(sequence);

        // Then
        state.Should().Be("STABLE");
    }

    [Fact]
    public void Be_RÉVEIL_when_rising_with_a_delta_of_at_most_10()
    {
        // Given
        int[] sequence = [-12, -8, -4];

        // When
        var state = PortalDetector.StateOf(sequence);

        // Then
        state.Should().Be("RÉVEIL");
    }
}