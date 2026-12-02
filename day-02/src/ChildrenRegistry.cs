using LanguageExt;
using static LanguageExt.Prelude;

namespace Enfants;

public static class ChildrenRegistry
{
    public static bool DeservesAGift(Option<string> representations)
        => Child.Parse(representations)
            .Exists(child => child.HasBeenMoreNiceThanNaughty());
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

    public bool HasBeenMoreNiceThanNaughty() => TimesNice > TimesNaughty;

    private int TimesNice => _behaviors.Count(behavior => behavior is NiceBehavior);

    private int TimesNaughty => _behaviors.Count(behavior => behavior is NaughtyBehavior);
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