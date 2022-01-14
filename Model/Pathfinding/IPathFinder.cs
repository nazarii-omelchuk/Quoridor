using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public interface IPathFinder
{
    bool PathToAnyExists(Point start, HashSet<Point> destinations, Field field);
    Option<int> FindShortestPathLenght(Point start, Point destination, Field field);
    Option<int> FindShortestPathToAny(Point start, HashSet<Point> destinations, Field field);
}