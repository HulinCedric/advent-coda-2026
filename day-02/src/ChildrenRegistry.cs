using LanguageExt;
using static LanguageExt.Prelude;

namespace Enfants;

public static class ChildrenRegistry
{
    public static bool DeserveAGift(string? potentialChildBehaviors)
        => ChildBehaviors.Parse(potentialChildBehaviors)
            .Exists(childBehaviors => childBehaviors.AreMoreNiceThanNaughty());
}

internal sealed class ChildBehaviors
{
    private readonly Seq<ChildBehavior> _behaviors;

    private ChildBehaviors(Seq<ChildBehavior> behaviors) => _behaviors = behaviors;

    public static Option<ChildBehaviors> Parse(Option<string> potentialChildBehaviors)
        => potentialChildBehaviors
            .Bind(ParseEachBehavior)
            .Map(behaviors => new ChildBehaviors(behaviors));

    private static Option<Seq<ChildBehavior>> ParseEachBehavior(string symbols)
        => Some(toSeq(symbols).Map(ChildBehavior.Parse))
            .Filter(behaviors => behaviors.ForAll(behavior => behavior.IsSome))
            .Map(behaviors => behaviors.Somes());

    public bool AreMoreNiceThanNaughty()
        => _behaviors.Count(behavior => behavior is NiceBehavior) >
           _behaviors.Count(behavior => behavior is NaughtyBehavior);
}

internal closed record ChildBehavior
{
    internal static Option<ChildBehavior> Parse(char potentialChildBehavior)
        => potentialChildBehavior switch
        {
            NiceBehavior.Symbol => new NiceBehavior(),
            NaughtyBehavior.Symbol => new NaughtyBehavior(),
            _ => Option<ChildBehavior>.None
        };
}

internal sealed record NiceBehavior : ChildBehavior
{
    internal const char Symbol = '+';
}

internal sealed record NaughtyBehavior : ChildBehavior
{
    internal const char Symbol = '-';
}