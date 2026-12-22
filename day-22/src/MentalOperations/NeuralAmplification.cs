using LanguageExt;

namespace Day22.MentalOperations;

public sealed record NeuralAmplification(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["@", var value]
            ? value.AsInteger().ToOperation(number => new NeuralAmplification(number))
            : Option<MentalOperation>.None;

    public override Option<int> Execute() => ToInt(3L * Value + 1L);
}