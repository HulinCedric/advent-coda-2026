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
                    _position = MoveForward();
                    lastResult = Scan(_position);
                    break;
                case 'B':
                    _position = MoveBackward();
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

    public Position MoveForward()
    {
        _position = direction switch
        {
            "N" => new Position(_position.X, _position.Y + 1),
            "S" => new Position(_position.X, _position.Y - 1),
            "E" => new Position(_position.X + 1, _position.Y),
            "W" => new Position(_position.X - 1, _position.Y),
            _ => _position
        };

        return _position;
    }

    public Position MoveBackward()
    {
        _position = direction switch
        {
            "N" => new Position(_position.X, _position.Y - 1),
            "S" => new Position(_position.X, _position.Y + 1),
            "E" => new Position(_position.X - 1, _position.Y),
            "W" => new Position(_position.X + 1, _position.Y),
            _ => _position
        };

        return _position;
    }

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

    public Position Teleport()
    {
        _position = new Position(0, 0);
        return _position;
    }

    public Position GetPosition() => _position;
}