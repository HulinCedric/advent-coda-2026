namespace Day22;

public sealed record Memory(Seq<Option<int>> Results)
{
    public static readonly Memory Empty = new([]);

    public Memory Remember(Option<int> result) => new(Results.Add(result));

    public Option<int> Recall(int line) => Results.ElementAtOrDefault(line - 1);

    public long Sum() => Results.Somes().Sum(value => (long)value);
}