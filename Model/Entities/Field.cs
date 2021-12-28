namespace Quoridor.Model.Entities;

public class Field
{
    private const int FieldHeight = 9;
    private const int FieldWidth = 9;
    private static readonly Point Player1StartPoint = new Point(4, 8);
    private static readonly Point Player2StartPoint = new Point(4, 0);

    public Point Player1Position { get; private set; }
    public Point Player2Position { get; private set; }
    public IReadOnlyCollection<Wall> Walls => _walls.AsReadOnly();
    private List<Wall> _walls = new();

    Field()
    {
        Player1Position = Player1StartPoint;
        Player2Position = Player2StartPoint;
    }

    public Error? PlaceWall(Wall newWall)
    {
        if (IsValid(newWall))
            return new Error("Invalid wall position");
        if (OverlapsWithPlacedWall(newWall))
            return new Error("Wall overlaps with placed one");
        _walls.Add(newWall);
        return null;
        
        bool IsValid(Wall wall) => wall.Position.X is >= 0 and < FieldWidth && 
                                   wall.Position.Y is >= 0 and < FieldHeight;
        
        bool OverlapsWithPlacedWall(Wall wall) =>
            _walls.Any(placedWall => placedWall.Position == wall.Position);
    }

    public Error? MovePlayer(Player player, Point newPoint)
    {
        if (!IsValid(newPoint))
            return new Error("Incorrect player position");
        if (IsPointTaken(newPoint))
        {
            if (GetPlayerPosition(player) == newPoint)
            {
                return new Error("Cant move to cell where are you currently");
            }
            return new Error("Cell is already taken by opponent");
        }
        SetPlayerPosition(player, newPoint);
        return null;
        
        bool IsValid(Point point) => point.X is >= 0 and < FieldWidth && 
                                     point.Y is >= 0 and < FieldHeight;

        bool IsPointTaken(Point point) => point == Player1Position || point == Player2Position;
    }

    private Point GetPlayerPosition(Player player)
    {
        return player is Player.First ? Player1Position : Player2Position;
    }

    private void SetPlayerPosition(Player player, Point newPosition)
    {
        if (player is Player.First)
            Player1Position = newPosition;
        else
            Player2Position = newPosition;
    }
}