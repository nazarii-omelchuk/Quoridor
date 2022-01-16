using System.Text;
using Quoridor.Model.Util;

namespace Quoridor.Model.Entities;


public class PositionNotOnField : Error
{
    public readonly Point Position;
    public PositionNotOnField(Point position) : base($"{position} is not on field")
    {
        Position = position;
    }
}

public class PositionAlreadyTaken : Error
{
    public readonly Point Position;
    public PositionAlreadyTaken(Point position) : base($"{position} is already taken by this or other player")
    {
        Position = position;
    }
}

public class InvalidWallPosition : Error
{
    public readonly Wall Wall;
    public InvalidWallPosition(Wall wall) : base($"{wall} is invalid wall position")
    {
        Wall = wall;
    }
}

public class WallOverlapsWithPlacedWall : Error
{
    public readonly Wall Wall;
    public WallOverlapsWithPlacedWall(Wall wall) : base($"{wall} overlaps with placed one")
    {
        Wall = wall;
    }
}


public class Field
{
    public const int Height = 9;
    public const int Width = 9;

    public Player Player1 { get; }
    public Player Player2 { get; }

    public IReadOnlyCollection<Wall> Walls => _walls.AsReadOnly();
    private readonly List<Wall> _walls = new();
    private readonly FieldCell[,] _cells;

    public Field() :
        this(new Player(PlayerNumber.First), new Player(PlayerNumber.Second))
    {

    }

    public Field(Player player1, Player player2)
    {
        Player1 = player1;
        Player2 = player2;
        _cells = GenerateCells();
    }

    private FieldCell[,] GenerateCells()
    {
        var cells = new FieldCell[Height, Width];
        foreach (var position in CellsCoordinates)
        {
            cells[position.Y, position.X] = new FieldCell(position);
        }

        foreach (var cell in cells)
        {
            var cellPosition = cell.Coordinates;
            if (IsOnField(cellPosition.Up()))
            {
                var neighbour =  CellAt(cells, cellPosition.Up());
                cell.NeighbourUp = neighbour;
                cell.AddAccessibleNeighbour(neighbour);
            }

            if (IsOnField(cellPosition.Right()))
            {
                var neighbour = CellAt(cells, cellPosition.Right());
                cell.NeighbourRight = neighbour;
                cell.AddAccessibleNeighbour(neighbour);
            }

            if (IsOnField(cellPosition.Down()))
            {
                var neighbour = CellAt(cells, cellPosition.Down());
                cell.NeighbourDown = neighbour;
                cell.AddAccessibleNeighbour(neighbour);
            }

            if (IsOnField(cellPosition.Left()))
            {
                var neighbour = CellAt(cells, cellPosition.Left());
                cell.NeighbourLeft = neighbour;
                cell.AddAccessibleNeighbour(neighbour);
            }
        }

        return cells;
    }

    public static List<Point> CellsCoordinates = (
        from x in Enumerable.Range(0, Height)
        from y in Enumerable.Range(0, Width)
        select new Point(x, y)).ToList();

    //TODO think if i need check for coordinates correctness
    public FieldCell CellAt(Point coordinates) =>
        CellAt(_cells, coordinates);

    // TODO think about making separate class for field grid
    private static FieldCell CellAt(FieldCell[,] cells, Point coordinates) =>
        cells[coordinates.Y, coordinates.X];

    public Result<Error> MovePlayer(PlayerNumber playerNumber, Point newPosition)
    {
        if (!IsOnField(newPosition))
            return new PositionNotOnField(newPosition);
        Player player = GetPlayer(playerNumber);
        if (IsPointTaken(newPosition))
            return new PositionAlreadyTaken(newPosition);
        player.Position = newPosition;
        return new Ok<Error>();

        bool IsPointTaken(Point point) => point == Player1.Position || point == Player2.Position;
    }

    private bool IsOnField(Point point) => point.X is >= 0 and < Width &&
                                           point.Y is >= 0 and < Height;

    public Player GetPlayer(PlayerNumber number) =>
        number is PlayerNumber.First ? Player1 : Player2;

    public Result<Error> PlaceWall(Wall newWall)
    {
        if (!IsWalidPosition(newWall))
            return new InvalidWallPosition(newWall);
        if (OverlapsWithPlacedWalls(newWall))
            return new WallOverlapsWithPlacedWall(newWall);
        _walls.Add(newWall);
        BlockWays(newWall);
        return new Ok<Error>();

        bool IsWalidPosition(Wall wall) => wall.Position.X is >= 0 and < Width - 1 &&
                                           wall.Position.Y is >= 0 and < Height - 1;

        bool OverlapsWithPlacedWalls(Wall wall) =>
            _walls.Any(placedWall => Overlaps(placedWall, wall));

        bool Overlaps(Wall wall1, Wall wall2)
        {
            if (wall1 == wall2)
                return true;
            if (wall1.Orientation != wall2.Orientation)
                return wall1.Position == wall2.Position;

            if (wall1.Orientation is Orientation.Horizontal)
            {
                return wall1.Position == wall2.Position.Right() ||
                       wall1.Position == wall2.Position.Left();
            }
            else
            {
                return wall1.Position == wall2.Position.Up() ||
                       wall1.Position == wall2.Position.Down();
            }
        }
    }

    /// <summary>
    /// Blocks way between cells where new all is placed
    /// </summary>
    private void BlockWays(Wall newWall)
    {
        var (newWallOrientation, wallPosition) = newWall;
        var cellAboveLeft = CellAt(wallPosition);
        var cellAboveRight = CellAt(wallPosition.Right());
        var cellBelowLeft = CellAt(wallPosition.Down());
        var cellBelowRight = CellAt(wallPosition.Down().Right());
        if (newWallOrientation is Orientation.Horizontal)
        {

            BlockWayBetween(cellAboveLeft, cellBelowLeft);
            BlockWayBetween(cellAboveRight, cellBelowRight);
        }
        else
        {
            BlockWayBetween(cellAboveLeft, cellAboveRight);
            BlockWayBetween(cellBelowLeft, cellBelowRight);
        }
    }

    private void BlockWayBetween(FieldCell cell1, FieldCell cell2)
    {
        cell1.RemoveFromAccessibleNeighbours(cell2);
        cell2.RemoveFromAccessibleNeighbours(cell1);
    }

    public Result<List<Error>> PlaceWalls(IEnumerable<Wall> walls)
    {
        var errorList = new List<Error>();
        foreach (var wall in walls)
        {
            var placeResult = PlaceWall(wall);
            if (placeResult.IsError)
                errorList.Add(placeResult.GetErrorValue());
        }
        if (errorList.Any())
            return errorList;
        return new Ok<List<Error>>();
    }

    /*
 Map format:
 f - from
 t - to
 horizontal wall - ■■■
 vertical wall -  █
0 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
1 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
2 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
3 │   │   │   │   │   │   │   │   │   │
  ─── ─── ─── ─── ─── ─── ─── ─── ───
4 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
5 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
6 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
7 │   │   │   │   │   │   │   │   │   │
   ─── ─── ─── ─── ─── ─── ─── ─── ───
8 │   │   │   │   │   │   │   │   │   │
    0   1   2   3   4   5   6   7   8
*/
    public override string ToString()
    {
        var result = new StringBuilder();
        foreach (var y in Enumerable.Range(0, Height))
        {
            var upperLine = new StringBuilder($"{y} │");
            var bottomLine = new StringBuilder("  ");
            foreach (var x in Enumerable.Range(0, Width))
            {
                var cell = CellAt((x, y));
                var separator1 = cell.AccessibleNeighbours.Contains(cell.NeighbourRight)
                    ? "│"
                    : "█";
                if (x != Width - 1)
                    upperLine.Append($"   {separator1}");

                var separator2 = cell.AccessibleNeighbours.Contains(cell.NeighbourDown)
                    ? "───"
                    : "■■■";
                bottomLine.Append($" {separator2}");
            }
            upperLine.Append("   │\n");
            bottomLine.Append("\n");
            if (y == Height - 1)
            {
                bottomLine = new StringBuilder("   ");
                bottomLine.Append(string.Join(" ", Enumerable.Range(0, 9).Select(i => $" {i} ")));
            }
            result
                .Append(upperLine)
                .Append(bottomLine);
        }
        return result.ToString();
    }

    public void RemoveWall(Wall removedWall)
    {
        if (!_walls.Contains(removedWall))
            return;
        _walls.Remove(removedWall);
        RestoreWays(removedWall);
    }

    private void RestoreWays(Wall removedWall)
    {
        var (newWallOrientation, wallPosition) = removedWall;
        var cellAboveLeft = CellAt(wallPosition);
        var cellAboveRight = CellAt(wallPosition.Right());
        var cellBelowLeft = CellAt(wallPosition.Down());
        var cellBelowRight = CellAt(wallPosition.Down().Right());
        if (newWallOrientation is Orientation.Horizontal)
        {

            UnBlockWayBetween(cellAboveLeft, cellBelowLeft);
            UnBlockWayBetween(cellAboveRight, cellBelowRight);
        }
        else
        {
            UnBlockWayBetween(cellAboveLeft, cellAboveRight);
            UnBlockWayBetween(cellBelowLeft, cellBelowRight);
        }
    }

    private void UnBlockWayBetween(FieldCell cell1, FieldCell cell2)
    {
        cell1.AddAccessibleNeighbour(cell2);
        cell2.AddAccessibleNeighbour(cell1);
    }
}