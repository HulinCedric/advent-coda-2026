using LanguageExt;

namespace Day22.MentalOperations;

public sealed record UnstableDecision(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["?", var value]
            ? value.AsInteger().ToOperation(number => new UnstableDecision(number))
            : Option<MentalOperation>.None;

    public override Option<int> Execute()
        => ToInt(int.IsEvenInteger(Value) ? Value / 2 : 5L * Value);
}