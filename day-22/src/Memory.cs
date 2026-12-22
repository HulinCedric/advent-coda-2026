using LanguageExt;

namespace Day22;

public sealed record Memory(Seq<Option<int>> Results)
{
    private static readonly Memory Empty = new(Seq<Option<int>>.Empty);

    public static Memory Interpret(IEnumerable<string> lines)
        => lines.Aggregate(
            Empty,
            (memory, line) => memory.Remember(
                MentalOperation.Parse(line, memory).Bind(operation => operation.Execute())));

    private Memory Remember(Option<int> result) => new(Results.Add(result));

    public Option<int> Recall(int line) => Results.ElementAtOrDefault(line - 1);

    public long Sum() => Results.Somes().Sum(v => (long)v);
}

public closed record MentalOperation
{
    public abstract Option<int> Execute();

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => line.Split(' ', 2) switch
        {
            _ when line.Split(" & ") is [var left, var right] => ParseFusion(left, right, memory),
            ["@", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new NeuralAmplification(number)),
            ["!", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new TraumaticInversion(number)),
            ["?", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new UnstableDecision(number)),
            ["~", var value] => Prelude.parseInt(value).Map(MentalOperation (number) => new MentalCompression(number)),
            ["#", _] => ReadValue(line, memory).Map(MentalOperation (number) => new MemorialLink(number)),
            _ => Option<MentalOperation>.None
        };

    private static Option<MentalOperation> ParseFusion(string left, string right, Memory memory)
        => from a in ReadValue(left, memory)
            from b in ReadValue(right, memory)
            select (MentalOperation)new MemoryFusion(a, b);

    private static Option<int> ReadValue(string text, Memory memory)
        => text.StartsWith("# ", StringComparison.Ordinal)
            ? Prelude.parseInt(text[2..]).Bind(memory.Recall)
            : Prelude.parseInt(text);

    private static Option<int> ToInt(long value)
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

    public sealed record MemoryFusion(int Left, int Right) : MentalOperation
    {
        public override Option<int> Execute() => ToInt((long)Left * Left + (long)Right * Right);
    }
}