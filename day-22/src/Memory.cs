using Day22.MentalOperations;
using LanguageExt;

namespace Day22;

public sealed record Memory(Seq<Option<int>> Results)
{
    private static readonly Memory Empty = new(Seq<Option<int>>.Empty);

    public static Memory Interpret(IEnumerable<string> lines)
        => lines.Aggregate(
            Empty,
            (memory, line) => memory.Remember(
                MentalOperation.Parse(line, memory).Bind(operation => operation.Execute())));

    private Memory Remember(Option<int> result) => new(Results.Add(result));

    public Option<int> Recall(int line) => Results.ElementAtOrDefault(line - 1);

    public long Sum() => Results.Somes().Sum(v => (long)v);
}