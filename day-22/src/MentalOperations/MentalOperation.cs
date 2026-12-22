using LanguageExt;

namespace Day22.MentalOperations;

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

    protected static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;
}