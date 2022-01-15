using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

using Distance = Int32;
    
public class AStarPathfinder : IPathFinder
{
    private const int Infinity = int.MaxValue;
    private class AStarCell
    {
        public int DistanceFromStart { get; set; }
        public int HeuristicDistanceToEnd { get; set; }
        public int Distance => DistanceFromStart + HeuristicDistanceToEnd;

        public AStarCell(int distanceFromStart, int heuristicDistanceToEnd)
        {
            DistanceFromStart = distanceFromStart;
            HeuristicDistanceToEnd = heuristicDistanceToEnd;
        }
    }

    private readonly AStarCell[,] _aStarCells = new AStarCell[Field.Height, Field.Width];

    public AStarPathfinder()
    {
        CreateCells();

        void CreateCells()
        {
            foreach (var (x, y) in Field.GetCellsCoordinates())
            {
                _aStarCells[y, x] = new AStarCell(Infinity, Infinity);
            }
        }
    }

    public bool PathToAnyExists(Point start, HashSet<Point> destinations, Field field)
    {
        throw new NotImplementedException();
    }

    public Option<int> FindShortestPathLenght(Point start, Point destination, Field field)
    {
        ResetAStarCellValues();
        var unvisitedCells = new PriorityQueue<FieldCell, Distance>();
        var visitedCells = new HashSet<FieldCell>();
        var startCell = field.CellAt(start);
        var startAStarCell = AStarCellAt(startCell.Coordinates);
        startAStarCell.DistanceFromStart = 0;
        startAStarCell.HeuristicDistanceToEnd = HeuristicDistanceToEnd(startCell.Coordinates, destination);
        unvisitedCells.Enqueue(startCell, 0);
        FieldCell cell;
        while (unvisitedCells.TryDequeue(out cell, out _))
        {
            visitedCells.Add(cell);
            if (cell.Coordinates == destination)
                return DistanceTo(cell.Coordinates);
            foreach (var neighbour in cell.AccessibleNeighbours)
            {
                AStarCell neighbourCell = AStarCellAt(neighbour.Coordinates);
                int distanceFromStart = DistanceTo(cell) + 1;
                if (distanceFromStart < neighbourCell.DistanceFromStart)
                {
                    neighbourCell.DistanceFromStart = distanceFromStart;
                    neighbourCell.HeuristicDistanceToEnd = HeuristicDistanceToEnd(neighbour.Coordinates, destination);
                    if (!visitedCells.Contains(neighbour))
                        unvisitedCells.Enqueue(neighbour, neighbourCell.Distance);
                }
            }
        }
        return Option<int>.None;
    }

    private int DistanceTo(FieldCell cell) =>
        DistanceTo(cell.Coordinates);

    private int DistanceTo(Point coordinates) =>
        AStarCellAt(coordinates).DistanceFromStart;

    private AStarCell AStarCellAt(Point coordinates) =>
        _aStarCells[coordinates.Y, coordinates.X];


    private int HeuristicDistanceToEnd(Point from, Point to)
    {
        return Math.Abs(from.X - to.X) + Math.Abs(from.Y - to.Y);
    }

    public Option<int> FindShortestPathToAny(Point start, HashSet<Point> destinations, Field field)
    {
        throw new NotImplementedException();
    }

    private void ResetAStarCellValues()
    {
        foreach (var (x, y) in Field.GetCellsCoordinates())
        {
            var cell = _aStarCells[y, x];
            cell.DistanceFromStart = Infinity;
            cell.HeuristicDistanceToEnd = Infinity;
        }
    }
}