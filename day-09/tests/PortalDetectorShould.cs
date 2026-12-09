using System.Globalization;

namespace Day09.Tests;

public class PortalDetectorShould
{
    [Fact]
    public Task Count_the_sequences_of_the_measures_file_in_each_state()
    {
        // Given
        var lines = File.ReadAllLines("measures");

        // When
        var countsByState = lines
            .Select(line => line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(temperature => int.Parse(temperature, CultureInfo.InvariantCulture))
                .ToArray())
            .Select(PortalDetector.StateOf)
            .GroupBy(state => state)
            .OrderBy(states => states.Key, StringComparer.Ordinal)
            .Select(states => $"{states.Key}: {states.Count()}");

        // Then
        return Verify(string.Join('\n', countsByState));
    }
}