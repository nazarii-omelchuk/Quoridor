using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public interface IPathFinder
{
    bool PathToAnyExists(Point from, List<Point> destinations, Field field);
    Option<int> FindShortestPathLenght(Point from, Point to, Field field);
}