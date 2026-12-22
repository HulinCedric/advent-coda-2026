using LanguageExt;

namespace Day22.MentalOperations;

public sealed record MemoryFusion(int Left, int Right) : MentalOperation
{
    public override Option<int> Execute() => ToInt((long)Left * Left + (long)Right * Right);
}