using NUnit.Framework;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;
using Quoridor.Model.Util;

namespace ModelTest;

public abstract class AbstractPathfinderTests
{
    protected abstract IPathFinder CreatePathFinder();

    protected Field _field;
    protected IPathFinder _pathFinder;
    [SetUp]
    public void Setup()
    {
        var player1 = new Player(PlayerNumber.First);
        var player2 = new Player(PlayerNumber.First);
        _field = new Field(player1, player2);
        _pathFinder = CreatePathFinder();
        _pathFinder.Init(_field);
    }

    [Test]
    public void Correctly_calculates_straight_path()
    {
        var from = new Point(0, 0);
        var to = new Point(0, 8);
        Option<int> shortestPath = _pathFinder.FindShortestPathLenght(from, to);
        Assert.True(shortestPath.HasValue);
        Assert.AreEqual(8, shortestPath.Get());
    }

    [Test]
    public void Correctly_calculates_path_over_1_wall()
    {
        var from = new Point(0, 0);
        var to = new Point(0, 8);
        _field.PlaceWall(new Wall(Orientation.Horizontal, new Point(0, 5)));
        Option<int> shortestPath = _pathFinder.FindShortestPathLenght(from, to);
        Assert.True(shortestPath.HasValue);
        Assert.AreEqual(12, shortestPath.Get());
    }
}

[TestFixture]
public class PathfinderTests
{
    private class DepthSearchPathFinderTest : AbstractPathfinderTests
    {
        protected override IPathFinder CreatePathFinder()
        {
            return new DepthSearchPathfinder();
        }
    }
}