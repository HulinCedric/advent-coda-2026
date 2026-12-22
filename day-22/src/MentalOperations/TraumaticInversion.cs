using LanguageExt;

namespace Day22.MentalOperations;

public sealed record TraumaticInversion(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["!", var value]
            ? value.AsInteger().ToOperation(number => new TraumaticInversion(number))
            : Option<MentalOperation>.None;

    public override Option<int> Execute() => ToInt(-7L - Value);
}