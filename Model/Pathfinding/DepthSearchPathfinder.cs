using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public class DepthSearchPathfinder : IPathFinder
{
    private FieldCell[,] _cells = new FieldCell[Field.Height, Field.Height];
    private Field? _field;
    private List<Wall> _lastWalls = new();

    public DepthSearchPathfinder()
    {
    }
    
    public void Init(Field field)
    {
        _field = field;
        _cells = GenerateFieldCells(_field.Walls);
        _lastWalls = new List<Wall>();
    }

    private FieldCell[,] GenerateFieldCells(IEnumerable<Wall> walls)
    {
        var cells = GenerateClearFieldCells();
        foreach (var wall in walls)
        {
            BlockWays(cells, wall);
            _lastWalls.Add(wall);
        }

        return cells;
    }

    /// <summary>
    /// Generates field cells for field without walls
    /// </summary>
    private FieldCell[,] GenerateClearFieldCells()
    {
        var cells = new FieldCell[Field.Height, Field.Width];
        var coordinates =
            from x in Enumerable.Range(0, Field.Height)
            from y in Enumerable.Range(0, Field.Width)
            select (x, y);
        foreach (var (x, y) in coordinates)
        {
            var cellPosition = new Point(x, y);
            var fieldCell = new FieldCell(
                Position: cellPosition,
                WayUpExists:   !IsOnTopEdge(cellPosition),
                WayLeftExists: !IsOnLeftEdge(cellPosition),
                WayDownExists: !IsOnBottomEdge(cellPosition),
                WayRightExist: !IsOnRightEdge(cellPosition));
            cells[y, x] = fieldCell;
        }
        return cells;

        bool IsOnTopEdge(Point cellPosition) => cellPosition.Y == 0;
        bool IsOnRightEdge(Point cellPosition) => cellPosition.X == Field.Width - 1;
        bool IsOnBottomEdge(Point cellPosition) => cellPosition.Y == Field.Height - 1;
        bool IsOnLeftEdge(Point cellPosition) => cellPosition.X == 0;
    }

    /// <summary>
    /// Blocks ways closed by new wall on field cells
    /// </summary>
    private void BlockWays(FieldCell[,] cells, Wall newWall)
    {
        var (wallOrientation, wallPosition) = newWall;
        if (wallOrientation is Orientation.Horizontal)
        {
            var cellAbove1 = GetCell(cells, wallPosition);
            var cellAbove2 = GetCell(cells, wallPosition.Right());
            cellAbove1.WayDownExists = false;
            cellAbove2.WayDownExists = false;
            var cellBelow1 = GetCell(cells, wallPosition.Down());
            var cellBelow2 = GetCell(cells, wallPosition.Down().Right());
            cellBelow1.WayUpExists = false;
            cellBelow2.WayUpExists = false;
        }
        else
        {
            var cellToLeft1 = GetCell(cells, wallPosition);
            var cellToLeft2 = GetCell(cells, wallPosition.Down());
            cellToLeft1.WayRightExist = false;
            cellToLeft2.WayRightExist = false;
            var cellToRight1 = GetCell(cells, wallPosition.Right());
            var cellToRight2 = GetCell(cells, wallPosition.Right().Down());
            cellToRight1.WayLeftExists = false;
            cellToRight2.WayLeftExists = false;
        }
    }

    private FieldCell GetCell(Point coordinates) =>
        GetCell(_cells, coordinates);

    private FieldCell GetCell(FieldCell[,] fieldCells, Point coordinates) =>
        fieldCells[coordinates.Y, coordinates.X];

    public Option<int> FindShortestPathLenght(Point from, Point to)
    {
        // TODO add check for walls change
        if (_field is null)
            throw new InvalidOperationException("You must initialize pathfinder before");
        if (HaveWallsChanged(_field.Walls, _lastWalls))
            _cells = GenerateFieldCells(_field.Walls);
        return FindRecursively(
            GetCell(from),
            GetCell(to),
            0,
            new List<FieldCell>(),
            Option<int>.None);
        
        Option<int> FindRecursively(FieldCell start, FieldCell destination,
            int depth, List<FieldCell> traversedNodes, Option<int> currentShortestPath)
        {
            if (start == destination)
                return depth;
            if (traversedNodes.Contains(start))
                return Option<int>.None;
            traversedNodes.Add(start);
            var newNodes = new List<FieldCell>();
            if (start.WayUpExists)
                newNodes.Add(GetCell(start.Position.Up()));
            if (start.WayRightExist)
                newNodes.Add(GetCell(start.Position.Right()));
            if (start.WayDownExists)
                newNodes.Add(GetCell(start.Position.Down()));
            if (start.WayLeftExists)
                newNodes.Add(GetCell(start.Position.Left()));
            foreach (var newNode in newNodes)
            {
                var result = FindRecursively(
                    newNode, destination, depth + 1, traversedNodes, currentShortestPath);
                if (result.IsEmpty)
                    continue;
                if (currentShortestPath.IsEmpty)
                {
                    currentShortestPath = result;
                }
                else
                    currentShortestPath = Math.Min(currentShortestPath.Get(), result.Get());
            }

            return currentShortestPath;
        }
    }

    private bool HaveWallsChanged(IReadOnlyCollection<Wall> walls1, List<Wall> walls2)
    {
        if (walls1.Count != walls2.Count)
            return true;
        foreach (var (wall1, wall2) in Enumerable.Zip(walls1, walls2))
        {
            if (wall1 != wall2)
                return true;
        }
        return false;
    }

}