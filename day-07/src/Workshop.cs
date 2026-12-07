using Workshop.Events;

namespace Workshop;

public class Workshop
{
    private readonly List<IWorkshopEvent> _events = [];

    public void Login(string elf)
        => _events.Add(new LoginEvent(DateTime.Now, elf));

    public void Logout(string elf)
        => _events.Add(new LogoutEvent(DateTime.UtcNow, elf));

    public void Assemble(string elf, int quantity, string toy)
        => _events.Add(new AssemblyEvent(DateTime.Now, elf, quantity, toy));

    public void PackageToys(string elf, int quantity, string toy)
        => _events.Add(new PackagingEvent(DateTime.Now, elf, quantity, toy));

    public void Repair(string elf, string obj)
        => _events.Add(new RepairEvent(DateTime.Now, elf, obj));

    public IReadOnlyList<IWorkshopEvent> Events => _events.AsReadOnly();
}