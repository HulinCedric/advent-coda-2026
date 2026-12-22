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

        throw new ArgumentException($"'{mentalOperation}' is not a recognized operation");
    }
}