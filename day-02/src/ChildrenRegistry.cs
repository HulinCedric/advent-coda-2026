using LanguageExt;

namespace Enfants;

public static class ChildrenRegistry
{
    public static bool DeserveAGift(string? potentialChildBehaviors)
        => ChildBehaviors.Parse(potentialChildBehaviors)
            .Exists(childBehaviors => childBehaviors.AreMoreNiceThanNaughty());
}

public class ChildBehaviors
{
    private const char NiceBehavior = '+';
    private const char NaughtyBehavior = '-';
    private readonly Seq<ChildBehavior> _behaviors;

    private ChildBehaviors(Seq<ChildBehavior> behaviors) => _behaviors = behaviors;

    public static Option<ChildBehaviors> Parse(string? potentialChildBehaviors)
    {
        if (string.IsNullOrEmpty(potentialChildBehaviors))
            return Option<ChildBehaviors>.None;

        if (potentialChildBehaviors.Any(c => c != '+' && c != '-'))
            return Option<ChildBehaviors>.None;

        return new ChildBehaviors(Prelude.Seq(NewMethod(potentialChildBehaviors)));
    }

    public bool AreMoreNiceThanNaughty()
        => _behaviors.Count(behavior => behavior is NiceBehavior) > _behaviors.Count(behavior => behavior is NaughtyBehavior);

    private static IEnumerable<ChildBehavior> NewMethod(string potentialChildBehaviors)
    {
        foreach (var childBehavior in potentialChildBehaviors)
        {
            if (childBehavior == NiceBehavior)
                yield return new NiceBehavior();
            else if (childBehavior == NaughtyBehavior)
                yield return new NaughtyBehavior();
        }
    }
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