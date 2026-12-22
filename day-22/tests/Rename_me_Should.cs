using LanguageExt;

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

    [Theory]
    [InlineData("~ 20", 4)]
    [InlineData("~ 25", 5)]
    [InlineData("~ 30", 5)]
    public void Mental_compression(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    // TODO Memorial link
    // TODO A Fusion of Memories

    // TODO une référence pointe vers une ligne inexistante
    // TODO une référence pointe vers une ligne invalide
    // TODO une compression (`~`) reçoit une valeur négative
    // TODO un calcul dépasse les limites d’un entier
    [Theory]
    [InlineData(" ! 4", "malformed operation")]
    [InlineData("! ! 4", "malformed operation")]
    [InlineData("! a", "malformed operation")]
    [InlineData("* 4", "unknown symbol")]
    [InlineData("~ -20", "negative value for compression")]
    public void Invalid_operation(string mentalOperation, string because)
        => Calculate(mentalOperation).Should().BeNone(because);

    private static Option<int> Calculate(string mentalOperation)
    {
        // Traumatic_inversion
        if (mentalOperation.StartsWith('!'))
        {
            var value = ParseValue(mentalOperation);

            return value.Map(v => -v - 7);
        }

        // Neural_amplification
        if (mentalOperation.StartsWith('@'))
        {
            var value = ParseValue(mentalOperation);

            return value.Map(v => 3 * v + 1);
        }

        // Unstable_decision
        if (mentalOperation.StartsWith('?'))
        {
            var value = ParseValue(mentalOperation);

            return from v in value
                let isEven = int.IsEvenInteger(v)
                select isEven
                    ? v / 2
                    : v * 5;
        }

        // Mental_compression
        if (mentalOperation.StartsWith('~'))
        {
            var value = ParseValue(mentalOperation);

            return value.Filter(v => v >= 0).Map(v => (int)Math.Floor(Math.Sqrt(v)));
        }

        return Option<int>.None;
    }

    private static Option<int> ParseValue(string mentalOperation) => Prelude.parseInt(mentalOperation[2..]);
}