using LanguageExt;

namespace Day22.MentalOperations;

public sealed record UnstableDecision(int Value) : MentalOperation
{
    public override Option<int> Execute()
        => ToInt(int.IsEvenInteger(Value) ? Value / 2 : 5L * Value);
}