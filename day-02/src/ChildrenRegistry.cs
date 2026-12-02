namespace Enfants;

public static class A
{
    public static bool B(string? potentialChildBehaviors)
    {
        if (string.IsNullOrEmpty(potentialChildBehaviors))
            return false;

        var childBehaviors = potentialChildBehaviors;

        int y = 0;
        int z = 0;

        foreach (char childBehavior in childBehaviors)
        {
            if (childBehavior == '+') y++;
            else if (childBehavior == '-') z++;
            else return false;
        }

        return y > z;
    }
}