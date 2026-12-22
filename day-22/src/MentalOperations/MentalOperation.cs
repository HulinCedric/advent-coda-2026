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

    public Option<int> Execute()
        => Calculate() is >= int.MinValue and <= int.MaxValue and var result
            ? (int)result
            : Option<int>.None;

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => Parsers
            .Choose(parse => parse(line.Split(' '), memory))
            .Head;

    protected abstract long Calculate();
}