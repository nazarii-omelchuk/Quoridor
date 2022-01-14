using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public class AStarPathfinder : IPathFinder
{
    public bool PathToAnyExists(Point start, HashSet<Point> destinations, Field field)
    {
        throw new NotImplementedException();
    }

    public Option<int> FindShortestPathLenght(Point start, Point destination, Field field)
    {
        throw new NotImplementedException();
    }

    public Option<int> FindShortestPathToAny(Point start, HashSet<Point> destinations, Field field)
    {
        throw new NotImplementedException();
    }
}