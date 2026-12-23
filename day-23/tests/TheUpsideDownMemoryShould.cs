namespace Day23.Tests;

public class TheUpsideDownMemoryShould
{
    [Fact]
    public void Contain_12567_critical_entities()
        => new GlobalMemory(File.ReadAllText("memory.json")).CriticalEntities.Should().HaveCount(12567);
}