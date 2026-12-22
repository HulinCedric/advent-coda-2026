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
        => Calculate()
            .Filter(result => result is >= int.MinValue and <= int.MaxValue)
            .Map(result => (int)result);

    public static Option<MentalOperation> Parse(string line, Memory memory)
        => Parsers
            .Choose(parse => parse(line.Split(' '), memory))
            .Head;

    protected abstract Option<long> Calculate();
}