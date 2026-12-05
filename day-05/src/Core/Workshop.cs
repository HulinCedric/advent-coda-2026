namespace Day05.Core;

public sealed record Workshop(string Name, IEnumerable<Elf> TopElves);

public sealed record Elf(string Name, long TotalScore, DateOnly LastProductionDate);