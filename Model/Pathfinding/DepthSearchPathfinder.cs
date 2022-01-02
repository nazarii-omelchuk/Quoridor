using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public class DepthSearchPathfinder : IPathFinder
{

    private class DijkstraFieldCell : FieldCell
    {
        public int Distance { get; set; }

        public DijkstraFieldCell(Point Position,
            bool WayUpExists, bool WayRightExist,
            bool WayDownExists, bool WayLeftExists,
            int distance=Int32.MaxValue) :
            base(Position, WayUpExists, WayRightExist, WayDownExists, WayLeftExists)
        {
            Distance = distance;
        }
    }
    private DijkstraFieldCell[,] _cells = new DijkstraFieldCell[Field.Height, Field.Height];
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

    private DijkstraFieldCell[,] GenerateFieldCells(IEnumerable<Wall> walls)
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
    private DijkstraFieldCell[,] GenerateClearFieldCells()
    {
        var cells = new DijkstraFieldCell[Field.Height, Field.Width];
        var coordinates =
            from x in Enumerable.Range(0, Field.Height)
            from y in Enumerable.Range(0, Field.Width)
            select (x, y);
        foreach (var (x, y) in coordinates)
        {
            var cellPosition = new Point(x, y);
            var fieldCell = new DijkstraFieldCell(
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
    private void BlockWays(DijkstraFieldCell[,] cells, Wall newWall)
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

    private DijkstraFieldCell GetCell(Point coordinates) =>
        GetCell(_cells, coordinates);

    private DijkstraFieldCell GetCell(DijkstraFieldCell[,] fieldCells, Point coordinates) =>
        fieldCells[coordinates.Y, coordinates.X];

    public Option<int> FindShortestPathLenght(Point from, Point to)
    {
        // TODO add check for walls change
        if (_field is null)
            throw new InvalidOperationException("You must initialize pathfinder before");
        if (HaveWallsChanged(_field.Walls, _lastWalls))
            _cells = GenerateFieldCells(_field.Walls);

        var startNode = GetCell(from);
        startNode.Distance = 0;
        var endNode = GetCell(to);
        var unvisitedNodes = new Queue<DijkstraFieldCell>();
        var visitedNodes = new List<DijkstraFieldCell>();
        unvisitedNodes.Enqueue(startNode);
        while (unvisitedNodes.Any())
        {
            var node = unvisitedNodes.Dequeue();
            visitedNodes.Add(node);
            foreach (var neighbour in GetReachableNeighbours(node))
            {
                neighbour.Distance =  Math.Min(neighbour.Distance, node.Distance + 1);
                if (!visitedNodes.Contains(neighbour))
                    unvisitedNodes.Enqueue(neighbour);
            }
        }
        if (endNode.Distance == Int32.MaxValue)
            return Option<int>.None;
        return endNode.Distance;
    }

    private List<DijkstraFieldCell> GetReachableNeighbours(DijkstraFieldCell cell)
    {
        var reachableNeighbours = new List<DijkstraFieldCell>();
        if (cell.WayUpExists)
        {
            reachableNeighbours.Add(GetCell(cell.Position.Up()));
        }
        if (cell.WayRightExist)
        {
            reachableNeighbours.Add(GetCell(cell.Position.Right()));
        }
        if (cell.WayDownExists)
        {
            reachableNeighbours.Add(GetCell(cell.Position.Down()));
        }
        if (cell.WayLeftExists)
        {
            reachableNeighbours.Add(GetCell(cell.Position.Left()));
        }

        return reachableNeighbours;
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