using LanguageExt;

namespace Day22.MentalOperations;

public closed record MentalOperation
{
    private static readonly Seq<Func<string[], Memory, Option<MentalOperation>>> Parsers =
    [
        NeuralAmplification.Parse,
        TraumaticInversion.Parse,
        UnstableDecision.Parse,
        MentalCompression.Parse,
        MemorialLink.Parse,
        MemoryFusion.Parse
    ];

    public abstract Option<int> Execute();

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => Parsers
            .Choose(parse => parse(line.Split(' '), memory))
            .Head;

    protected static Option<int> ToInt(long value)
        => value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : Option<int>.None;
}