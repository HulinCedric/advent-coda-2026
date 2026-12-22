using LanguageExt;

namespace Day22.Tests;

public class Rename_me_Should
{
    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    [InlineData("@ 715827882", 2147483647)]
    public void Neural_amplification(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("! 3", -10)]
    [InlineData("! 5", -12)]
    [InlineData("! 10", -17)]
    [InlineData("! 2147483641", -2147483648)]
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

    [Theory]
    [InlineData("4 & 3", 25)]
    [InlineData("5 & 2", 29)]
    public void Fusion_of_memories(string mentalOperation, int result)
        => Calculate(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData(new[] { "@ 4", "# 1" }, 13)]
    [InlineData(new[] { "@ 4", "! 3", "# 2" }, -10)]
    public void Memorial_link(string[] memory, int lastResult)
        => Interpret(memory).Last().Should().Be(lastResult);

    // TODO une référence pointe vers une ligne inexistante
    // TODO une référence pointe vers une ligne invalide
    [Theory]
    [InlineData(" ! 4", "malformed operation")]
    [InlineData("! ! 4", "malformed operation")]
    [InlineData("! a", "malformed operation")]
    [InlineData("!", "malformed operation")]
    [InlineData("!x4", "malformed operation")]
    [InlineData("* 4", "unknown symbol")]
    [InlineData("~ -20", "negative value for compression")]
    [InlineData("@ 715827883", "integer overflow")]
    [InlineData("! 2147483642", "integer overflow")]
    [InlineData("? 999999999", "integer overflow")]
    [InlineData("46341 & 0", "integer overflow")]
    [InlineData("? 4000000000", "value out of integer range")]
    [InlineData("@ 6148914691236517205", "value out of integer range")]
    public void Invalid_operation(string mentalOperation, string because)
        => Calculate(mentalOperation).Should().BeNone(because);

    private static Seq<Option<int>> Interpret(string[] memory)
        => memory.Aggregate(
            Seq<Option<int>>.Empty,
            (results, mentalOperation) => results.Add(Calculate(mentalOperation, results)));

    private static Option<int> Calculate(string mentalOperation) => Calculate(mentalOperation, []);

    private static Option<int> Calculate(string mentalOperation, Seq<Option<int>> previousResults)
    {
        // Traumatic_inversion
        if (mentalOperation.StartsWith("! ", StringComparison.Ordinal))
            return ParseValue(mentalOperation).Map(v => -v - 7L).Bind(ToInt);

        // Neural_amplification
        if (mentalOperation.StartsWith("@ ", StringComparison.Ordinal))
            return ParseValue(mentalOperation).Map(v => 3L * v + 1L).Bind(ToInt);

        // Unstable_decision
        if (mentalOperation.StartsWith("? ", StringComparison.Ordinal))
            return ParseValue(mentalOperation)
                .Map(v => long.IsEvenInteger(v) ? v / 2L : 5L * v)
                .Bind(ToInt);

        // Mental_compression
        if (mentalOperation.StartsWith("~ ", StringComparison.Ordinal))
            return ParseValue(mentalOperation).Filter(v => v >= 0L).Map(v => (int)Math.Floor(Math.Sqrt(v)));

        // Memorial_link
        if (mentalOperation.StartsWith("# ", StringComparison.Ordinal))
            return Prelude.parseInt(mentalOperation[2..])
                .Bind(line => previousResults.ElementAtOrDefault(line - 1));

        // Fusion_of_memories
        if (mentalOperation.Split(" & ") is [var left, var right])
            return (from a in ParseInteger(left)
                    from b in ParseInteger(right)
                    select a * a + b * b)
                .Bind(ToInt);

        return Option<int>.None;
    }

    private static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;

    private static Option<long> ParseValue(string mentalOperation)
        => ParseInteger(mentalOperation[2..]);

    private static Option<long> ParseInteger(string value)
        => Prelude.parseInt(value).Map(v => (long)v);
}