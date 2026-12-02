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

    public static Option<ChildBehaviors> Parse(string? potentialChildBehaviors)
        => Optional(potentialChildBehaviors)
            .Filter(behaviors => behaviors.Length > 0)
            .Bind(behaviors => toSeq(behaviors)
                .Traverse<Option, ChildBehavior>(behavior => ChildBehavior.Parse(behavior))
                .As())
            .Map(behaviors => new ChildBehaviors(behaviors.As()));

    public bool AreMoreNiceThanNaughty()
        => _behaviors.Count(behavior => behavior is NiceBehavior) > _behaviors.Count(behavior => behavior is NaughtyBehavior);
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