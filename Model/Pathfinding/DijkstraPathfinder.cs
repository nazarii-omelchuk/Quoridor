using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public class DijkstraPathfinder : IPathFinder
{

    private readonly int[,] _distancesFromStart = new int[Field.Height, Field.Height];
    private const int Infinity = int.MaxValue;

    private int DistanceTo(FieldCell cell) =>
        _distancesFromStart[cell.Coordinates.Y, cell.Coordinates.X];

    private void SetDistanceTo(FieldCell cell, int distance)
    {
        _distancesFromStart[cell.Coordinates.Y, cell.Coordinates.X] = distance;
    }

    public bool PathToAnyExists(Point start, List<Point> destinations, Field field)
    {
        var startCell = field.CellAt(start);
        var unvisitedCells = new Queue<FieldCell>();
        unvisitedCells.Enqueue(startCell);
        var visitedCells = new List<FieldCell>();
        while (unvisitedCells.Any())
        {
            var cell = unvisitedCells.Dequeue();
            visitedCells.Add(cell);
            if (destinations.Contains(cell.Coordinates))
                return true;
            foreach (var neighbour in cell.AccessibleNeighbours)
            {
                if (!visitedCells.Contains(neighbour))
                    unvisitedCells.Enqueue(neighbour);
            }
        }
        return false;    }

    public Option<int> FindShortestPathLenght(Point start, Point destination, Field field)
    {
        ResetDistances();
        var startCell = field.CellAt(start);

        SetDistanceTo(startCell, 0);
        var unvisitedCells = new Queue<FieldCell>();
        var visitedCells = new List<FieldCell>();
        unvisitedCells.Enqueue(startCell);
        while (unvisitedCells.Any())
        {
            var cell = unvisitedCells.Dequeue();
            var distanceToCell = DistanceTo(cell);
            visitedCells.Add(cell);
            foreach (var neighbour in cell.AccessibleNeighbours)
            {
                if (DistanceTo(neighbour) > distanceToCell + 1)
                    SetDistanceTo(neighbour, distanceToCell + 1);
                if (!visitedCells.Contains(neighbour))
                    unvisitedCells.Enqueue(neighbour);
            }
        }

        var endCell = field.CellAt(destination);
        var distanceToEndCell = DistanceTo(endCell);
        if (distanceToEndCell != Infinity)
            return distanceToEndCell;
        return Option<int>.None;
    }
    
    private void ResetDistances()
    {
        foreach (var (x, y) in Field.GetCellsCoordinates())
        {
            _distancesFromStart[y, x] = Infinity;
        }
    }
}