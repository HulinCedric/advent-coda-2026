namespace Day05.Core;

public interface IWorkshops
{
    Task<IReadOnlyList<Workshop>> TopElvesOfEachWorkshop();
}