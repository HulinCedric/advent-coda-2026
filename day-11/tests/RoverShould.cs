namespace Rover.Tests;

public class RoverShould
{
    private readonly Rover _rover = new();

    private static void AssertResultForCommands(
        string commands,
        Result expectedResult)
        => Assert.Equal(expectedResult, Rover.Execute(commands));

    [Fact]
    public void Should_start_at_origin_facing_North()
        => AssertResultForCommands("", new Result(new Position(0, 0), "N"));

    [Fact]
    public void Should_move_forward_when_facing_North()
        => AssertResultForCommands("M", new Result(new Position(0, 1), "N", "DANGER"));

    [Fact]
    public void Should_turn_right_and_move_east()
        => AssertResultForCommands("RM", new Result(new Position(1, 0), "E", "DANGER"));

    [Fact]
    public void Should_turn_left_and_move_west()
        => AssertResultForCommands("LM", new Result(new Position(-1, 0), "W", "DANGER"));

    [Fact]
    public void Should_move_backward_correctly_when_facing_North()
        => AssertResultForCommands("B", new Result(new Position(0, -1), "N", "DANGER"));

    [Fact]
    public void Should_follow_a_complex_sequence_of_commands()
        => AssertResultForCommands("MMRMMLM", new Result(new Position(2, 3), "N", "DANGER"));

    [Fact]
    public void Teleportation_should_reset_position_to_origin()
        => AssertResultForCommands("MMRMMT", new Result(new Position(0, 0), "E", "SAFE"));

    [Fact]
    public void Scanning_should_not_change_the_position()
        => AssertResultForCommands("MMS", new Result(new Position(0, 2), "N", "DANGER"));

    [Fact]
    public void Reading_the_position_should_not_move_the_rover()
        => AssertResultForCommands("MMRMM", new Result(new Position(2, 2), "E", "SAFE"));
}