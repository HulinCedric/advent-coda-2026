using System.Globalization;

namespace Day22.Tests;

public class Rename_me_Should
{
    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    public void Neural_amplification(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    private static int Calculate(string mentalOperation)
    {
        var value = int.Parse(mentalOperation[2..], NumberStyles.Integer, CultureInfo.InvariantCulture);

        return 3 * value + 1;
    }
}