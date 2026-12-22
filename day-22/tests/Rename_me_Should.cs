using LanguageExt;

namespace Day22.Tests;

public class Rename_me_Should
{
    [Fact]
    public void Sum_the_lines_of_a_memory_fragment()
        => Sum("@ 4", "! 3").Should().Be(3);

    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    [InlineData("@ 715827882", 2147483647)]
    public void Neural_amplification(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("! 3", -10)]
    [InlineData("! 5", -12)]
    [InlineData("! 10", -17)]
    [InlineData("! 2147483641", -2147483648)]
    [InlineData("! -2147483648", 2147483641)]
    public void Traumatic_inversion(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("? 8", 4)]
    [InlineData("? 4", 2)]
    [InlineData("? 3", 15)]
    [InlineData("? 5", 25)]
    public void Unstable_decision(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("~ 20", 4)]
    [InlineData("~ 25", 5)]
    [InlineData("~ 30", 5)]
    public void Mental_compression(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("4 & 3", 25)]
    [InlineData("5 & 2", 29)]
    public void Fusion_of_memories(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData(new[] { "@ 4", "# 1" }, 26)]
    [InlineData(new[] { "@ 4", "! 3", "# 2" }, -7)]
    public void Memorial_link(string[] memory, int sum) => Sum(memory).Should().Be(sum);

    [Fact]
    public void Fusion_with_a_linked_memory()
        => Sum("@ 4", "# 1 & 2").Should().Be(186);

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
        => Sum(mentalOperation).Should().Be(0, because);

    private static long Sum(params string[] memory) => Interpret(memory).Sum();

    private static Memory Interpret(string[] mentalOperations)
        => mentalOperations.Aggregate(
            Memory.Empty,
            (memory, mentalOperation) => memory.Remember(Calculate(mentalOperation, memory)));

    private static Option<int> Calculate(string mentalOperation, Memory memory)
    {
        // Traumatic_inversion
        if (mentalOperation.StartsWith("! ", StringComparison.Ordinal))
            return MentalOperation.Parse(mentalOperation, memory).Bind(operation => operation.Execute());

        // Neural_amplification
        if (mentalOperation.StartsWith("@ ", StringComparison.Ordinal))
            return MentalOperation.Parse(mentalOperation, memory).Bind(operation => operation.Execute());

        // Unstable_decision
        if (mentalOperation.StartsWith("? ", StringComparison.Ordinal))
            return MentalOperation.Parse(mentalOperation, memory).Bind(operation => operation.Execute());

        // Mental_compression
        if (mentalOperation.StartsWith("~ ", StringComparison.Ordinal))
            return MentalOperation.Parse(mentalOperation, memory).Bind(operation => operation.Execute());

        // Fusion_of_memories
        if (mentalOperation.Split(" & ") is [var left, var right])
            return (from a in ParseIntegerOrReference(left, memory)
                    from b in ParseInteger(right)
                    select a * a + b * b)
                .Bind(MentalOperation.ToInt);

        // Memorial_link
        if (mentalOperation.StartsWith("# ", StringComparison.Ordinal))
            return MentalOperation.Parse(mentalOperation, memory).Bind(operation => operation.Execute());

        return Option<int>.None;
    }

    private static Option<long> ParseIntegerOrReference(string value, Memory memory)
        => value.StartsWith("# ", StringComparison.Ordinal)
            ? ParseReference(value, memory).Map(v => (long)v)
            : ParseInteger(value);

    private static Option<int> ParseReference(string value, Memory memory)
        => Prelude.parseInt(value[2..]).Bind(memory.Recall);

    private static Option<long> ParseInteger(string value) => Prelude.parseInt(value).Map(v => (long)v);
}

public sealed record Memory(Seq<Option<int>> Results)
{
    public static readonly Memory Empty = new(Seq<Option<int>>.Empty);

    public Memory Remember(Option<int> result) => new(Results.Add(result));

    public Option<int> Recall(int line) => Results.ElementAtOrDefault(line - 1);

    public long Sum() => Results.Somes().Sum(v => (long)v);
}

public abstract record MentalOperation
{
    private MentalOperation()
    {
    }

    public abstract Option<int> Execute();

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => line.Split(' ', 2) switch
        {
            ["@", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new NeuralAmplification(number)),
            ["!", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new TraumaticInversion(number)),
            ["?", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new UnstableDecision(number)),
            ["~", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new MentalCompression(number)),
            ["#", var value] => Prelude.parseInt(value).Bind(memory.Recall).Map(MentalOperation (number) => new MemorialLink(number)),
            _ => Option<MentalOperation>.None
        };

    internal static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;

    public sealed record NeuralAmplification(int Value) : MentalOperation
    {
        public override Option<int> Execute() => ToInt(3L * Value + 1L);
    }

    public sealed record TraumaticInversion(int Value) : MentalOperation
    {
        public override Option<int> Execute() => ToInt(-7L - Value);
    }

    public sealed record UnstableDecision(int Value) : MentalOperation
    {
        public override Option<int> Execute()
            => ToInt(int.IsEvenInteger(Value) ? Value / 2 : 5L * Value);
    }

    public sealed record MentalCompression(int Value) : MentalOperation
    {
        public override Option<int> Execute()
            => Value >= 0
                ? (int)Math.Floor(Math.Sqrt(Value))
                : Option<int>.None;
    }

    public sealed record MemorialLink(int Value) : MentalOperation
    {
        public override Option<int> Execute() => Value;
    }
}