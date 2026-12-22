using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MemorialLink(int Value) : MentalOperation
{
    public override Option<int> Execute() => Value;
}