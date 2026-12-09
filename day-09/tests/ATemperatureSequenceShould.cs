using FluentAssertions;

namespace Day09.Tests;

public class ATemperatureSequenceShould
{
    [Fact]
    public void Be_DORMANT_when_constant_at_or_below_zero()
    {
        // Given
        int[] sequence = [-12, -12, -12];

        // When
        var state = PortalDetector.StateOf(sequence);

        // Then
        state.Should().Be("DORMANT");
    }

    [Fact]
    public void Be_STABLE_when_constant_above_zero()
    {
        // Given
        int[] sequence = [6, 6, 6];

        // When
        var state = PortalDetector.StateOf(sequence);

        // Then
        state.Should().Be("STABLE");
    }
}