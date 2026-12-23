using System.Text.Json;

namespace Day23;

public sealed record GlobalMemory(IReadOnlyList<Entity> Entities)
{
    public static GlobalMemory Parse(ReadOnlySpan<byte> json)
        => JsonSerializer.Deserialize<GlobalMemory>(json, JsonSerializerOptions.Web)!;

    public IEnumerable<Entity> CriticalEntities() => Entities.Where(entity => entity.IsCritical());

    public Entity Heart()
    {
        var mostLinkedId = Entities
            .SelectMany(entity => entity.Links)
            .CountBy(link => link)
            .MaxBy(linkCount => linkCount.Value)
            .Key;

        return Entities.Single(entity => entity.Id == mostLinkedId);
    }

    public IEnumerable<Entity> Weaknesses() => Entities.Where(entity => entity.HasWeakness());

    public Entity Flaw() => Entities.Single(entity => entity.EvokesFlaw());
}

public sealed record Entity(string Id, string Type, string Name, IReadOnlyList<string> Links, Entity.AttributeValues Attributes)
{
    public bool IsCritical() => Type == "ENTITY";

    public bool HasWeakness() => Attributes.Weakness;

    public bool EvokesFlaw() => Name.Contains("flaw", StringComparison.OrdinalIgnoreCase);

    public string? Trigger() => Attributes.Trigger;

    public sealed record AttributeValues(bool Weakness, string? Trigger);
}