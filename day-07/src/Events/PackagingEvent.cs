namespace Workshop.Events;

public record PackagingEvent(
    DateTimeOffset Timestamp,
    string Elf,
    int Quantity,
    string Toy
) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} a emballé {Quantity} {Toy}";
}