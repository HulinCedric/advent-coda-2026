namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public sealed record Rover
{
    private string _direction;
    private Position _position;

    public Rover() : this("N", new Position(0, 0))
    {
    }

    public Rover(string direction, Position position)
    {
        _direction = direction;
        _position = position;
    }

    public static Result Execute(string commands)
    {
        var rover = new Rover();
        var position = rover._position;
        var direction = rover._direction;
        if (string.IsNullOrEmpty(commands)) return new Result(position, direction);

        foreach (char command in commands)
        {
            switch (command)
            {
                case 'L':
                    direction = TurnLeft(direction);
                    break;
                case 'R':
                    direction = TurnRight(direction);
                    break;
                case 'M':
                    position = MoveForward(position, direction);
                    break;
                case 'B':
                    position = MoveBackward(position, direction);
                    break;
                case 'S':
                    break;
                case 'T':
                    position = Teleport();
                    break;
            }
        }

        return new Result(position, direction, Scan(position));
    }

    private static string TurnLeft(string direction)
    {
        string[] order = { "N", "W", "S", "E" };
        return order[(Array.IndexOf(order, direction) + 1) % 4];
    }

    public static string TurnRight(string direction)
    {
        string[] order = { "N", "E", "S", "W" };
        return order[(Array.IndexOf(order, direction) + 1) % 4];
    }

    private static Position MoveForward(Position position, string direction)
        => direction switch
        {
            "N" => new Position(position.X, position.Y + 1),
            "S" => new Position(position.X, position.Y - 1),
            "E" => new Position(position.X + 1, position.Y),
            "W" => new Position(position.X - 1, position.Y),
            _ => position
        };

    private static Position MoveBackward(Position position, string direction)
        => direction switch
        {
            "N" => new Position(position.X, position.Y - 1),
            "S" => new Position(position.X, position.Y + 1),
            "E" => new Position(position.X - 1, position.Y),
            "W" => new Position(position.X + 1, position.Y),
            _ => position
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

    private static Position Teleport() => new(0, 0);
}