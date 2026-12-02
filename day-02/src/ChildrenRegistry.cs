namespace Enfants;

public static class ChildrenRegistry
{
    private const char NiceBehavior = '+';
    private const char NaughtyBehavior = '-';

    public static bool DeserveAGift(string? potentialChildBehaviors)
    {
        if (string.IsNullOrEmpty(potentialChildBehaviors))
            return false;

        if (potentialChildBehaviors.Any(c => c != NiceBehavior && c != NaughtyBehavior))
            return false;

        var childBehaviors = potentialChildBehaviors;

        var giftDeservingThreshold = GiftDeservingThreshold(childBehaviors);

        return giftDeservingThreshold > 0;
    }

    private static int GiftDeservingThreshold(string childBehaviors)
    {
        var giftDeservingThreshold = 0;

        foreach (var childBehavior in childBehaviors)
        {
            giftDeservingThreshold += GiftRegardingBehavior(childBehavior);
        }

        return giftDeservingThreshold;
    }

    private static int GiftRegardingBehavior(char childBehavior)
    {
        if (childBehavior == NiceBehavior) return 1;
        if (childBehavior == NaughtyBehavior) return -1;
        return 0;
    }
}