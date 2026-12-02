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

        int y = 0;
        int z = 0;

        foreach (char childBehavior in childBehaviors)
        {
            if (childBehavior == NiceBehavior) y++;
            else if (childBehavior == NaughtyBehavior) z++;
            else return false;
        }

        return y > z;
    }
}