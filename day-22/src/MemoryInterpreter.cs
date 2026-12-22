using Day22.MentalOperations;

namespace Day22;

public static class MemoryInterpreter
{
    public static long Sum(params IEnumerable<string> lines) => Interpret(lines).Sum();

    private static Memory Interpret(IEnumerable<string> lines)
        => lines.Aggregate(
            Memory.Empty,
            (memory, line) => memory.Remember(
                MentalOperation.Parse(line, memory).Bind(operation => operation.Execute())));
}