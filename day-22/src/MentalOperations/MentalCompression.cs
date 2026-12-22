using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MentalCompression(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["~", var value]
            ? value.AsInteger().ToOperation(number => new MentalCompression(number))
            : Option<MentalOperation>.None;

    public override Option<int> Execute()
        => Value >= 0
            ? (int)Math.Floor(Math.Sqrt(Value))
            : Option<int>.None;
}