using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace Quoridor.Model.Pathfinding;

public interface IPathFinder
{
    Option<int> FindShortestPathLenght(Point from, Point to);
}