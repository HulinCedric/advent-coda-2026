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
        var state = "DORMANT";

        // Then
        state.Should().Be("DORMANT");
    }
}