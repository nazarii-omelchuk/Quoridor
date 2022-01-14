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

    public bool PathToAnyExists(Point start, HashSet<Point> destinations, Field field)
    {
        var startCell = field.CellAt(start);
        var unvisitedCells = new Queue<FieldCell>();
        unvisitedCells.Enqueue(startCell);
        var visitedCells = new HashSet<FieldCell>();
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
        return false;
    }

    public Option<int> FindShortestPathLenght(Point start, Point destination, Field field)
    {
        CalculateDistances(start, field);
        var endCell = field.CellAt(destination);
        var distanceToEndCell = DistanceTo(endCell);
        if (distanceToEndCell != Infinity)
            return distanceToEndCell;
        return Option<int>.None;
    }

    public Option<int> FindShortestPathToAny(Point start, HashSet<Point> destinations, Field field)
    {
        CalculateDistances(start, field);
        var destinationCells = destinations.Select(field.CellAt);
        int minDistance = destinationCells.Select(cell => DistanceTo(cell)).Min();
        if (minDistance is Infinity)
            return Option<int>.None;
        return minDistance;
    }

    private void ResetDistances()
    {
        foreach (var (x, y) in Field.GetCellsCoordinates())
        {
            _distancesFromStart[y, x] = Infinity;
        }
    }

    private void CalculateDistances(Point start, Field field)
    {
        ResetDistances();
        var startCell = field.CellAt(start);

        SetDistanceTo(startCell, 0);
        var unvisitedCells = new Queue<FieldCell>();
        var visitedCells = new HashSet<FieldCell>();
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
    }
}