namespace Workshop.Events;

public record AssemblyEvent(
    DateTime Timestamp,
    string Elf,
    int Quantity,
    string Toy
) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} a assemblé {Quantity} {Toy}";
}