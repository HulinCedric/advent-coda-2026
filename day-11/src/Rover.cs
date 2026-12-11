namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public sealed record Rover(string Direction, Position Position)
{
    public Rover() : this("N", new Position(0, 0))
    {
    }

    public static Result Execute(string commands)
    {
        var rover = new Rover();
        if (string.IsNullOrEmpty(commands)) return new Result(rover.Position, rover.Direction);

        foreach (char command in commands)
        {
            rover = command switch
            {
                'L' => rover.TurnLeft(),
                'R' => rover.TurnRight(),
                'M' => rover.MoveForward(),
                'B' => rover.MoveBackward(),
                'S' => rover,
                'T' => rover.Teleport(),
                _ => rover
            };
        }

        return new Result(rover.Position, rover.Direction, rover.Scan());
    }

    private Rover TurnLeft()
    {
        string[] order = { "N", "W", "S", "E" };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover TurnRight()
    {
        string[] order = { "N", "E", "S", "W" };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover MoveForward()
        => this with
        {
            Position = Direction switch
            {
                "N" => new Position(Position.X, Position.Y + 1),
                "S" => new Position(Position.X, Position.Y - 1),
                "E" => new Position(Position.X + 1, Position.Y),
                "W" => new Position(Position.X - 1, Position.Y),
                _ => Position
            }
        };

    private Rover MoveBackward()
        => this with
        {
            Position = Direction switch
            {
                "N" => new Position(Position.X, Position.Y - 1),
                "S" => new Position(Position.X, Position.Y + 1),
                "E" => new Position(Position.X - 1, Position.Y),
                "W" => new Position(Position.X + 1, Position.Y),
                _ => Position
            }
        };

    private string Scan()
    {
        if ((Position.X + Position.Y) % 4 != 0)
        {
            return "DANGER";
        }
        else
        {
            return "SAFE";
        }
    }

    private Rover Teleport() => this with { Position = new Position(0, 0) };
}