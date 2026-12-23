using System.Text.Json;

namespace Day23;

public class GlobalMemory(string json)
{
    private readonly JsonElement _entities = JsonElement.Parse(json).GetProperty("entities");

    public IReadOnlyList<string> CriticalEntities
        =>
        [
            .. _entities.EnumerateArray()
                .Where(entity => entity.GetProperty("type").ValueEquals("ENTITY"))
                .Select(entity => entity.GetProperty("id").GetString()!)
        ];

    public string Heart
        => _entities.EnumerateArray()
            .SelectMany(entity => entity.GetProperty("links").EnumerateArray())
            .CountBy(link => link.GetString()!)
            .MaxBy(linkCount => linkCount.Value)
            .Key;

    public IReadOnlyList<string> Weaknesses
        =>
        [
            .. _entities.EnumerateArray()
                .Where(entity => entity.GetProperty("attributes").TryGetProperty("weakness", out var weakness)
                                 && weakness.GetBoolean())
                .Select(entity => entity.GetProperty("id").GetString()!)
        ];
}