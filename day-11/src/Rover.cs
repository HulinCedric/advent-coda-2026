namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public record Rover
{
    private string _direction;
    private Position _position;

    public Rover()
    {
        _direction = "N";
        _position = new Position(0, 0);
    }

    public Result Execute(string commands)
    {
        if (string.IsNullOrEmpty(commands)) return new Result(_position, _direction);

        foreach (char command in commands)
        {
            switch (command)
            {
                case 'L':
                    _direction = TurnLeft(_direction);
                    break;
                case 'R':
                    _direction = TurnRight(_direction);
                    break;
                case 'M':
                    _position = MoveForward(_position, _direction);
                    break;
                case 'B':
                    _position = MoveBackward(_position, _direction);
                    break;
                case 'S':
                    break;
                case 'T':
                    _position = Teleport();
                    break;
            }
        }

        return new Result(_position, _direction, Scan(_position));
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