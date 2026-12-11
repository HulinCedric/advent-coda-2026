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
        string? lastResult = null;

        foreach (char command in commands)
        {
            switch (command)
            {
                case 'L':
                    TurnLeft();
                    lastResult = Scan(_position);
                    break;
                case 'R':
                    TurnRight();
                    lastResult = Scan(_position);
                    break;
                case 'M':
                    _position = MoveForward(_position);
                    lastResult = Scan(_position);
                    break;
                case 'B':
                    _position = MoveBackward(_position);
                    lastResult = Scan(_position);
                    break;
                case 'S':
                    lastResult = Scan(_position);
                    break;
                case 'T':
                    _position = Teleport();
                    lastResult = Scan(_position);
                    break;
            }
        }

        return new Result(GetPosition(), direction, lastResult);
    }

    public void TurnLeft()
    {
        string[] order = { "N", "W", "S", "E" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
    }

    public void TurnRight()
    {
        string[] order = { "N", "E", "S", "W" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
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

    public Position GetPosition() => _position;
}