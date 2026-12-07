namespace Workshop.Events;

public record PackagingEvent(
    DateTime Timestamp,
    string Elf,
    int Quantity,
    string Toy
) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} a emballé {Quantity} {Toy}";
}