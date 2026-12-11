namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public class Rover
{
    private Position _position;
    private string direction;

    public Rover()
    {
        direction = "N";
        _position = new Position(0, 0);
    }

    public Result Execute(string commands)
    {
        if (string.IsNullOrEmpty(commands)) return new Result(_position, direction);

        foreach (char command in commands)
        {
            switch (command)
            {
                case 'L':
                    direction = TurnLeft();
                    break;
                case 'R':
                    direction = TurnRight();
                    break;
                case 'M':
                    _position = MoveForward(_position);
                    break;
                case 'B':
                    _position = MoveBackward(_position);
                    break;
                case 'S':
                    break;
                case 'T':
                    _position = Teleport();
                    break;
            }
        }

        return new Result(_position, direction, Scan(_position));
    }

    public string TurnLeft()
    {
        string[] order = { "N", "W", "S", "E" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
        return direction;
    }

    public string TurnRight()
    {
        string[] order = { "N", "E", "S", "W" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
        return direction;
    }

    public Position MoveForward(Position position)
        => direction switch
        {
            "N" => new Position(position.X, position.Y + 1),
            "S" => new Position(position.X, position.Y - 1),
            "E" => new Position(position.X + 1, position.Y),
            "W" => new Position(position.X - 1, position.Y),
            _ => position
        };

    public Position MoveBackward(Position position)
        => direction switch
        {
            "N" => new Position(position.X, position.Y - 1),
            "S" => new Position(position.X, position.Y + 1),
            "E" => new Position(position.X - 1, position.Y),
            "W" => new Position(position.X + 1, position.Y),
            _ => position
        };

    public static string Scan(Position position)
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

    public static Position Teleport() => new(0, 0);
}