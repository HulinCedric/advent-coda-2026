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

        var behaveNicely = 0;
        var behaveNaughtily = 0;

        foreach (var childBehavior in childBehaviors)
        {
            if (childBehavior == NiceBehavior) behaveNicely++;
            else if (childBehavior == NaughtyBehavior) behaveNaughtily++;
        }

        return behaveNicely > behaveNaughtily;
    }
}