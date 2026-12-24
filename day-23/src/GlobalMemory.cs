using System.Text.Json;

namespace Day23;

public static class GlobalMemoryExtensions
{
    extension(ReadOnlySpan<byte> json)
    {
        public GlobalMemory ToMemory() => JsonSerializer.Deserialize<GlobalMemory>(json, JsonSerializerOptions.Web)!;
    }
}

public sealed record GlobalMemory(IReadOnlyList<Entity> Entities)
{
    public IEnumerable<Entity> CriticalEntities() => Entities.Where(entity => entity.IsCritical());

    public Entity Heart() => CriticalEntities().MaxBy(entity => entity.Links.Count)!;

    public IEnumerable<Entity> Weaknesses() => Entities.Where(entity => entity.HasWeakness());

    public Entity Flaw() => Entities.Single(entity => entity.EvokesFlaw());
}

public sealed record Entity(string Id, string Type, string Name, IReadOnlyList<string> Links, Entity.AttributeValues Attributes)
{
    public bool IsCritical() => Type == "ENTITY";

    public bool HasWeakness() => Attributes.Weakness;

    public bool EvokesFlaw() => Name.Contains("flaw", StringComparison.OrdinalIgnoreCase);

    public string? Description() => Attributes.Description;

    public string? Trigger() => Attributes.Trigger;

    public sealed record AttributeValues(string? Description, bool Weakness, string? Trigger);
}