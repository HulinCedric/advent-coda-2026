using LanguageExt;

namespace Day22.MentalOperations;

public sealed record NeuralAmplification(int Value) : MentalOperation
{
    public override Option<int> Execute() => ToInt(3L * Value + 1L);
}