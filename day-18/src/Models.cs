using LanguageExt;

namespace Sleigh;

public class Sleigh : Dictionary<Child, string>
{
    private Sleigh(IDictionary<Child, string> dictionary) : base(dictionary)
    {
    }

    public static Sleigh WithLoads(Seq<(Child child, string)> loads)
        => new(loads.ToDictionary(kv => kv.child, kv => kv.Item2));
}

public record Gift(string Name);

public record ManufacturedGift(string BarCode);

public record Child(string Name);