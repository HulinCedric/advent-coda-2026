using FluentAssertions;

namespace Day09.Tests;

public class PortalDetectorShould
{
    [Fact]
    public void Count_the_sequences_of_the_statement_example_in_each_state()
    {
        // Given
        string[] lines =
        [
            "-12 -12 -12",
            "-12 -8 -4",
            "-4 0 6",
            "6 6 6",
            "6 0 -6",
            "0 0 0",
            "-6 -6 -6",
            "-8 -4 0",
            "4 2 0",
            "-2 4 10",
        ];

        // When
        var countsByState = PortalDetector.CountSequencesInEachState(lines);

        // Then
        countsByState.Should().Be(
            """
            DANGER: 1
            DORMANT: 3
            OUVERTURE: 1
            RÉVEIL: 3
            STABLE: 2
            """);
    }

    [Fact]
    public Task Count_the_sequences_of_the_measures_file_in_each_state()
    {
        // Given
        var lines = File.ReadAllLines("measures");

        // When
        var countsByState = PortalDetector.CountSequencesInEachState(lines);

        // Then
        return Verify(countsByState);
    }
}