using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MemoryFusion(int Left, int Right) : MentalOperation
{
    public static Option<MentalOperation> Parse(string[] words, Memory memory)
        => words switch
        {
            [var left, "&", var right] => Fuse(left.AsInteger(), right.AsInteger()),
            ["#", var left, "&", var right] => Fuse(left.AsReference(memory), right.AsInteger()),
            [var left, "&", "#", var right] => Fuse(left.AsInteger(), right.AsReference(memory)),
            ["#", var left, "&", "#", var right] => Fuse(left.AsReference(memory), right.AsReference(memory)),
            _ => Option<MentalOperation>.None
        };

    public override Option<int> Execute() => ToInt((long)Left * Left + (long)Right * Right);

    private static Option<MentalOperation> Fuse(Option<int> left, Option<int> right)
        => from leftNumber in left
            from rightNumber in right
            select (MentalOperation)new MemoryFusion(leftNumber, rightNumber);
}