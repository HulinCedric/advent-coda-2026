namespace Workshop.Events;

public interface IWorkshopEvent
{
    DateTimeOffset Timestamp { get; }
    string Elf { get; }
}