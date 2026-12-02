using LanguageExt;
using static LanguageExt.Prelude;

namespace Enfants;

public static class ChildrenRegistry
{
    public static bool DeserveAGift(Option<string> representations)
        => Child.Parse(representations)
            .Exists(child => child.IsMoreNiceThanNaughty());
}

internal sealed class Child
{
    private readonly Seq<ChildBehavior> _behaviors;

    private Child(Seq<ChildBehavior> behaviors) => _behaviors = behaviors;

    public static Option<Child> Parse(Option<string> representations)
        => representations
            .Bind(ParseEachBehavior)
            .Map(behaviors => new Child(behaviors));

    private static Option<Seq<ChildBehavior>> ParseEachBehavior(string representations)
        => toSeq(representations)
            .Traverse(representation => ChildBehavior.Parse(representation))
            .As();

    public bool IsMoreNiceThanNaughty() => HaveBeenNice() > HaveBeenNaughty();

    private int HaveBeenNaughty() => _behaviors.Count(behavior => behavior is NaughtyBehavior);

    private int HaveBeenNice() => _behaviors.Count(behavior => behavior is NiceBehavior);
}

internal closed record ChildBehavior
{
    internal static Option<ChildBehavior> Parse(char representation)
        => representation switch
        {
            NiceBehavior.Representation => new NiceBehavior(),
            NaughtyBehavior.Representation => new NaughtyBehavior(),
            _ => None
        };
}

internal sealed record NiceBehavior : ChildBehavior
{
    internal const char Representation = '+';
}

internal sealed record NaughtyBehavior : ChildBehavior
{
    internal const char Representation = '-';
}