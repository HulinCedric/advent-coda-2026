namespace Day09.Tests;

public class PortalDetectorShould
{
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