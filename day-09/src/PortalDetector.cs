using System.Globalization;
using Day09.Sequences;

namespace Day09;

public static class PortalDetector
{
    public static string CountSequencesInEachState(IEnumerable<string> lines)
        => string.Join('\n', lines
            .Select(TemperaturesOf)
            .Select(TemperatureSequence.Interpret)
            .Select(StateOf)
            .GroupBy(state => state)
            .OrderBy(states => states.Key, StringComparer.Ordinal)
            .Select(states => $"{states.Key}: {states.Count()}"));

    public static string StateOf(TemperatureSequence sequence)
        => sequence switch
        {
            DormantSequence => "DORMANT",
            StableSequence => "STABLE",
            AwakeningSequence => "RÉVEIL",
            OpeningSequence => "OUVERTURE",
            DangerSequence => "DANGER",
        };

    private static Temperatures TemperaturesOf(string line)
        =>
        [
            .. line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(temperature => int.Parse(temperature, CultureInfo.InvariantCulture)),
        ];
}