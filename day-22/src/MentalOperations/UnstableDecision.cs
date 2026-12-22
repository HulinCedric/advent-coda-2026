namespace Day22.MentalOperations;

public sealed record UnstableDecision(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["?", var value]
            ? value.AsInteger().ToOperation(number => new UnstableDecision(number))
            : None;

    protected override long Calculate()
        => int.IsEvenInteger(Value)
            ? Value / 2L
            : Value * 5L;
}