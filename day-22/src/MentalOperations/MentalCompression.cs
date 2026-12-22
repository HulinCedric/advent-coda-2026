using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MentalCompression(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["~", var value]
            ? value.AsInteger()
                .Filter(number => number >= 0)
                .ToOperation(number => new MentalCompression(number))
            : Option<MentalOperation>.None;

    protected override long Calculate() => (long)Math.Floor(Math.Sqrt(Value));
}