using System.Globalization;
using Day09.Sequences;
using FluentAssertions;
using Reqnroll;

namespace Day09.Tests;

[Binding]
public sealed class TemperatureSequenceSteps
{
    private static readonly Dictionary<string, Type> SequenceTypes = new()
    {
        ["DORMANT"] = typeof(DormantSequence),
        ["STABLE"] = typeof(StableSequence),
        ["RÉVEIL"] = typeof(AwakeningSequence),
        ["OUVERTURE"] = typeof(OpeningSequence),
        ["DANGER"] = typeof(DangerSequence),
    };

    private int[] temperatures = [];
    private TemperatureSequence? sequence;

    [Given(@"^la séquence de températures (.+)$")]
    public void GivenTheTemperatureSequence(string temperatures)
        => this.temperatures =
        [
            .. temperatures
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(temperature => int.Parse(temperature, CultureInfo.InvariantCulture)),
        ];

    [When("on l’interprète")]
    public void WhenWeInterpretIt()
        => sequence = TemperatureSequence.Interpret(temperatures);

    [Then(@"^son état est (.+)$")]
    public void ThenItsStateIs(string state)
        => sequence.Should().BeOfType(SequenceTypes[state]);
}