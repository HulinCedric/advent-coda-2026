using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MentalCompression(int Value) : MentalOperation
{
    public override Option<int> Execute()
        => Value >= 0
            ? (int)Math.Floor(Math.Sqrt(Value))
            : Option<int>.None;
}