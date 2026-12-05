namespace Day05.Core;

public interface Workshops
{
    Task<IReadOnlyList<Workshop>> TopElvesOfEachWorkshop();
}