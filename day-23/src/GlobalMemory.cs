using System.Text.Json;

namespace Day23;

public class GlobalMemory(string json)
{
    private readonly JsonElement _entities = JsonElement.Parse(json).GetProperty("entities");

    public IReadOnlyList<string> CriticalEntities
        => IdsWhere(entity => entity.GetProperty("type").ValueEquals("ENTITY"));

    public string Heart
        => _entities.EnumerateArray()
            .SelectMany(entity => entity.GetProperty("links").EnumerateArray())
            .CountBy(link => link.GetString()!)
            .MaxBy(linkCount => linkCount.Value)
            .Key;

    public IReadOnlyList<string> Weaknesses
        => IdsWhere(entity => entity.GetProperty("attributes").TryGetProperty("weakness", out var weakness)
                              && weakness.GetBoolean());

    public string Flaw => FlawEntity.GetProperty("id").GetString()!;

    public string FlawTrigger => FlawEntity.GetProperty("attributes").GetProperty("trigger").GetString()!;

    private JsonElement FlawEntity
        => _entities.EnumerateArray()
            .Single(entity => entity.GetProperty("name").GetString()!.Contains("flaw", StringComparison.OrdinalIgnoreCase));

    private IReadOnlyList<string> IdsWhere(Func<JsonElement, bool> condition)
        =>
        [
            .. _entities.EnumerateArray()
                .Where(condition)
                .Select(entity => entity.GetProperty("id").GetString()!)
        ];
}