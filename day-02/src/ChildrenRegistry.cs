namespace Enfants;

public static class ChildrenRegistry
{
    private const char NiceBehavior = '+';
    private const char NaughtyBehavior = '-';

    public static bool B(string? potentialChildBehaviors)
    {
        if (string.IsNullOrEmpty(potentialChildBehaviors))
            return false;

        var childBehaviors = potentialChildBehaviors;

        int behaveNicely = 0;
        int behaveNaughtily = 0;

        foreach (char childBehavior in childBehaviors)
        {
            if (childBehavior == NiceBehavior) behaveNicely++;
            else if (childBehavior == NaughtyBehavior) behaveNaughtily++;
            else return false;
        }

        return behaveNicely > behaveNaughtily;
    }
}