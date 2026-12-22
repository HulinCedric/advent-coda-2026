using LanguageExt;

namespace Day22.MentalOperations;

public sealed record TraumaticInversion(int Value) : MentalOperation
{
    public override Option<int> Execute() => ToInt(-7L - Value);
}