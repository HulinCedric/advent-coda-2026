using System.Globalization;
using Day09.Sequences;
using FluentAssertions;
using Reqnroll;

namespace Day09.Tests;

[Binding]
public sealed class TemperatureSequenceSteps
{
    private int[] temperatures = [];
    private string state = "";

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
        => state = PortalDetector.StateOf(TemperatureSequence.Interpret(temperatures));

    [Then(@"^son état est (.+)$")]
    public void ThenItsStateIs(string expectedState)
        => state.Should().Be(expectedState);

    [Then(@"^son état n’est pas (.+)$")]
    public void ThenItsStateIsNot(string unexpectedState)
        => state.Should().NotBe(unexpectedState);
}