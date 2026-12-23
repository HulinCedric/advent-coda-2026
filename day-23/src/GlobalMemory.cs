using System.Text.Json;

namespace Day23;

public sealed record GlobalMemory(IReadOnlyList<Entity> Entities)
{
    public static GlobalMemory Parse(ReadOnlySpan<byte> json)
        => JsonSerializer.Deserialize<GlobalMemory>(json, JsonSerializerOptions.Web)!;

    public IReadOnlyList<string> CriticalEntities()
        => IdsWhere(entity => entity.Type == "ENTITY");

    public string Heart()
        => Entities
            .SelectMany(entity => entity.Links)
            .CountBy(link => link)
            .MaxBy(linkCount => linkCount.Value)
            .Key;

    public IReadOnlyList<string> Weaknesses()
        => IdsWhere(entity => entity.Attributes.Weakness);

    public string Flaw() => FlawEntity().Id;

    public string? FlawTrigger() => FlawEntity().Attributes.Trigger;

    private Entity FlawEntity()
        => Entities.Single(entity => entity.Name.Contains("flaw", StringComparison.OrdinalIgnoreCase));

    private IReadOnlyList<string> IdsWhere(Func<Entity, bool> condition)
        => [.. Entities.Where(condition).Select(entity => entity.Id)];
}

public sealed record Entity(string Id, string Type, string Name, IReadOnlyList<string> Links, Attributes Attributes);

public sealed record Attributes(bool Weakness, string? Trigger);