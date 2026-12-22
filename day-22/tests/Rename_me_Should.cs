using System.Globalization;

namespace Day22.Tests;

public class Rename_me_Should
{
    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    public void Neural_amplification(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("! 3", -10)]
    [InlineData("! 5", -12)]
    [InlineData("! 10", -17)]
    public void Traumatic_inversion(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("? 8", 4)]
    [InlineData("? 4", 2)]
    [InlineData("? 3", 15)]
    [InlineData("? 5", 25)]
    public void Unstable_decision(string mentalOperation, int result) => Calculate(mentalOperation).Should().Be(result);

    private static int Calculate(string mentalOperation)
    {
        // Traumatic_inversion
        if (mentalOperation.StartsWith('!'))
        {
            var value = int.Parse(mentalOperation[2..], NumberStyles.Integer, CultureInfo.InvariantCulture);

            return -value - 7;
        }

        // Neural_amplification
        if (mentalOperation.StartsWith('@'))
        {
            var value = int.Parse(mentalOperation[2..], NumberStyles.Integer, CultureInfo.InvariantCulture);

            return 3 * value + 1;
        }

        // Unstable_decision
        if (mentalOperation.StartsWith('?'))
        {
            var value = int.Parse(mentalOperation[2..], NumberStyles.Integer, CultureInfo.InvariantCulture);

            if (int.IsEvenInteger(value)) return value / 2;

            return value * 5;
        }

        throw new ArgumentException($"'{mentalOperation}' is not a recognized operation");
    }
}