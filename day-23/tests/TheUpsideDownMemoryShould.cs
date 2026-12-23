namespace Day23.Tests;

public class TheUpsideDownMemoryShould
{
    [Fact]
    public void Contain_12567_critical_entities()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).CriticalEntities().Should().HaveCount(12567);

    [Fact]
    public void Have_UD_CORE_as_its_heart()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Heart().Id.Should().Be("UD-CORE");

    [Fact]
    public void Have_MEM_PSI_as_its_only_weakness()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Weaknesses().Select(entity => entity.Id).Should().Equal("MEM-PSI");

    [Fact]
    public void Have_MEM_FAIL_as_its_flaw()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Flaw().Id.Should().Be("MEM-FAIL");

    [Fact]
    public void Have_a_flaw_that_HELLO_WORLD_can_activate()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Flaw().Trigger().Should().Be("HELLO_WORLD");
}