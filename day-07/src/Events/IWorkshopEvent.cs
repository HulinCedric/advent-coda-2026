namespace Workshop.Events;

public interface IWorkshopEvent
{
    DateTime Timestamp { get; }
    string Elf { get; }
}