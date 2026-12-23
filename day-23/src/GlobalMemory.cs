namespace Day23;

public record Entity(string Id, string Type);

public record GlobalMemory(IReadOnlyList<Entity> Entities)
{
    public IReadOnlyList<Entity> CriticalEntities
        => [.. Entities.Where(entity => entity.Type == "ENTITY")];
}