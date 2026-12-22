namespace Day22.Tests;

public class Rename_me_Should
{
    [Fact]
    public void Sum_the_lines_of_a_memory_fragment()
        => Sum("@ 4", "! 3").Should().Be(3);

    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    [InlineData("@ 715827882", 2147483647)]
    public void Neural_amplification(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("! 3", -10)]
    [InlineData("! 5", -12)]
    [InlineData("! 10", -17)]
    [InlineData("! 2147483641", -2147483648)]
    [InlineData("! -2147483648", 2147483641)]
    public void Traumatic_inversion(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("? 8", 4)]
    [InlineData("? 4", 2)]
    [InlineData("? 3", 15)]
    [InlineData("? 5", 25)]
    public void Unstable_decision(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("~ 20", 4)]
    [InlineData("~ 25", 5)]
    [InlineData("~ 30", 5)]
    public void Mental_compression(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("4 & 3", 25)]
    [InlineData("5 & 2", 29)]
    public void Fusion_of_memories(string mentalOperation, int result) => Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData(new[] { "@ 4", "# 1" }, 26)]
    [InlineData(new[] { "@ 4", "! 3", "# 2" }, -7)]
    public void Memorial_link(string[] memory, int sum) => Sum(memory).Should().Be(sum);

    [Fact]
    public void Fusion_with_a_linked_memory()
        => Sum("@ 4", "# 1 & 2").Should().Be(186);

    [Fact]
    public void Fusion_of_two_linked_memories()
        => Sum("@ 4", "! 3", "# 1 & # 2").Should().Be(272);

    [Fact]
    public void Ignore_a_fusion_linked_to_an_invalid_line()
        => Sum("~ -20", "# 1 & 2").Should().Be(0);

    [Fact]
    public void Sum_the_valid_lines_of_the_statement_fragment()
        => Sum("@ 4", "! 3", "? 8", "# 1 & # 3", "~ 50", "# 99").Should().Be(199);

    [Fact]
    public void Sum_the_memory_of_the_Upside_Down()
        => Sum(File.ReadAllLines("memory")).Should().Be(955444);

    [Theory]
    [InlineData(" ! 4", "malformed operation")]
    [InlineData("! ! 4", "malformed operation")]
    [InlineData("! a", "malformed operation")]
    [InlineData("!", "malformed operation")]
    [InlineData("!x4", "malformed operation")]
    [InlineData("* 4", "unknown symbol")]
    [InlineData("~ -20", "negative value for compression")]
    [InlineData("@ 715827883", "integer overflow")]
    [InlineData("! 2147483642", "integer overflow")]
    [InlineData("? 999999999", "integer overflow")]
    [InlineData("46341 & 0", "integer overflow")]
    [InlineData("? 4000000000", "value out of integer range")]
    [InlineData("@ 6148914691236517205", "value out of integer range")]
    [InlineData("# 99", "link to a missing line")]
    public void Invalid_operation(string mentalOperation, string because)
        => Sum(mentalOperation).Should().Be(0, because);

    private static long Sum(params string[] memory) => Memory.Interpret(memory).Sum();
}