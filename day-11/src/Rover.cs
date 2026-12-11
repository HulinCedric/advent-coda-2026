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
                'L' => TurnLeft(rover),
                'R' => TurnRight(rover),
                'M' => MoveForward(rover),
                'B' => MoveBackward(rover),
                'S' => rover,
                'T' => Teleport(rover),
                _ => rover
            };
        }

        return new Result(rover.Position, rover.Direction, Scan(rover.Position));
    }

    private static Rover TurnLeft(Rover rover)
    {
        string[] order = { "N", "W", "S", "E" };
        return rover with { Direction = order[(Array.IndexOf(order, rover.Direction) + 1) % 4] };
    }

    private static Rover TurnRight(Rover rover)
    {
        string[] order = { "N", "E", "S", "W" };
        return rover with { Direction = order[(Array.IndexOf(order, rover.Direction) + 1) % 4] };
    }

    private static Rover MoveForward(Rover rover)
        => rover with
        {
            Position = rover.Direction switch
            {
                "N" => new Position(rover.Position.X, rover.Position.Y + 1),
                "S" => new Position(rover.Position.X, rover.Position.Y - 1),
                "E" => new Position(rover.Position.X + 1, rover.Position.Y),
                "W" => new Position(rover.Position.X - 1, rover.Position.Y),
                _ => rover.Position
            }
        };

    private static Rover MoveBackward(Rover rover)
        => rover with
        {
            Position = rover.Direction switch
            {
                "N" => new Position(rover.Position.X, rover.Position.Y - 1),
                "S" => new Position(rover.Position.X, rover.Position.Y + 1),
                "E" => new Position(rover.Position.X - 1, rover.Position.Y),
                "W" => new Position(rover.Position.X + 1, rover.Position.Y),
                _ => rover.Position
            }
        };

    private static string Scan(Position position)
    {
        if ((position.X + position.Y) % 4 != 0)
        {
            return "DANGER";
        }
        else
        {
            return "SAFE";
        }
    }

    private static Rover Teleport(Rover rover) => rover with { Position = new Position(0, 0) };
}