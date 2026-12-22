using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MemorialLink(int Value) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words is ["#", var value]
            ? value.AsReference(memory).ToOperation(number => new MemorialLink(number))
            : Option<MentalOperation>.None;

    protected override Option<long> Calculate() => Value;
}