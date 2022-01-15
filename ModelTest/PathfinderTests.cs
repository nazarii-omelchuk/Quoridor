using System.Collections.Generic;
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
    }

    [Test]
    public void Correctly_calculates_straight_path()
    {
        var from = new Point(0, 0);
        var to = new Point(0, 8);
        Option<int> shortestPath = _pathFinder.FindShortestPathLenght(from, to, _field);
        Assert.True(shortestPath.HasValue);
        Assert.AreEqual(8, shortestPath.Get());
    }

    [Test]
    public void Correctly_calculates_path_over_1_wall()
    {
        var from = new Point(0, 0);
        var to = new Point(0, 8);
        _field.PlaceWall(new Wall(Orientation.Horizontal, new Point(0, 5)));
        Option<int> shortestPath = _pathFinder.FindShortestPathLenght(from, to, _field);
        Assert.True(shortestPath.HasValue);
        Assert.AreEqual(12, shortestPath.Get());
    }

    [Test]
    public void Correctly_calculate_path_over_walls1()
    {
        var walls = new Wall[]
        {
            new(Orientation.Horizontal, (3, 5)),
            new(Orientation.Horizontal, (4, 5)),
            new(Orientation.Horizontal, (5, 5)),
        };
        _field.PlaceWalls(walls);

        var from = new Point(4, 0); 
        var to = new Point(4, 8);
        Option<int> searchResult = _pathFinder.FindShortestPathLenght(from, to, _field);
        Assert.IsTrue(searchResult.HasValue);
        Assert.AreEqual(12, searchResult.Get());
    }

    
    /*
    Map format:
    f - from
    t - to
    horizontal wall - ■■■
    vertical wall -  █
    0 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    1 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    2 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    3 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    4 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    5 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    6 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    7 │   │   │   │   │   │   │   │   │   │
       ─── ─── ─── ─── ─── ─── ─── ─── ───
    8 │   │   │   │   │   │   │   │   │   │
        0   1   2   3   4   5   6   7   8
    */
    public static IEnumerable<TestCaseData> GetExistingPathCases()
    {
        /*
        0 │   │   │   │   │ f │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        1 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        2 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        3 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        4 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        5 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ■■■ ■■■ ■■■ ■■■ ■■■ ■■■
        6 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        7 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        8 │   │   │   │   │ t │   │   │   │   │
            0   1   2   3   4   5   6   7   8
               12 steps
        */
        yield return new TestCaseData(new Point(4, 0), new Point(4, 8), 12, 
            new Wall[] 
            {
                new(Orientation.Horizontal, (3, 5)),
                new(Orientation.Horizontal, (4, 5)),
                new(Orientation.Horizontal, (5, 5)),
            });
        /*
        horizontal wall - ■■■
        vertical wall -  █
        0 │ f │   │   █   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        1 │   │   │   █ t │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        2 │   │   │   █   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        3 │   │   │   █   │   │   │   │   │   │
           ─── ─── ■■■ ■■■ ─── ─── ─── ─── ───
        4 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        5 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        6 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        7 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        8 │   │   │   │   │   │   │   │   │   │
            0   1   2   3   4   5   6   7   8
        */
        yield return new TestCaseData(new Point(0, 0), new Point(3, 1), 12, 
            new Wall[] 
            {
                new(Orientation.Vertical, (2, 0)),
                new(Orientation.Vertical, (2, 2)),
                new(Orientation.Horizontal, (2, 3)),
            });
    }

    [Test, TestCaseSource(nameof(GetExistingPathCases))]
    public void Calculates_path_over_walls_correctly(Point from, Point to, int pathLength, Wall[] walls)
    {
        _field.PlaceWalls(walls);
        Option<int> searchResult = _pathFinder.FindShortestPathLenght(from, to, _field);
        Assert.IsTrue(searchResult.HasValue);
        Assert.AreEqual(pathLength, searchResult.Get());
    }
    
    
    
    public static IEnumerable<TestCaseData> GetNonExistingPathCases()
    {
        /*
        0 │   │   │   │   │ f │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        1 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        2 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        3 │   │   │   │   │   │   │   │   │   │
           ■■■ ■■■ ─── ─── ─── ─── ─── ─── ───
        4 │   █   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        5 │   █   │ t │   │   │   │   │   │   │
           ─── ■■■ ■■■ ■■■ ■■■ ■■■ ■■■ ■■■ ■■■
        6 │   │   │ f │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        7 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        8 │   │   │   │   │ t │   │   │   │   │
            0   1   2   3   4   5   6   7   8
               12 steps
        */
        yield return new TestCaseData(new Point(2, 6), new Point(2, 5), 
            new Wall[] 
            {
               new(Orientation.Horizontal, (0, 3)), 
               new(Orientation.Vertical, (0, 4)),
               new(Orientation.Horizontal, (1, 5)), 
               new(Orientation.Horizontal, (3, 5)), 
               new(Orientation.Horizontal, (5, 5)), 
               new(Orientation.Horizontal, (7, 5)),
            });
        
        /*
        0 │   │   │   │   │ f │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        1 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        2 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        3 │   │   │   │   │   │   │   │   │   │
           ─── ■■■ ■■■ ─── ─── ─── ─── ─── ───
        4 │   █   │   █   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        5 │   █   │ t █   │   │   │   │   │   │
           ─── ■■■ ■■■ ─── ─── ─── ─── ─── ───
        6 │   │   │ f │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        7 │   │   │   │   │   │   │   │   │   │
           ─── ─── ─── ─── ─── ─── ─── ─── ───
        8 │   │   │   │   │ t │   │   │   │   │
            0   1   2   3   4   5   6   7   8
               12 steps
        */
        yield return new TestCaseData(new Point(2, 6), new Point(2, 5), 
           new Wall[] 
           {
              new(Orientation.Horizontal, (1, 3)),
              new(Orientation.Horizontal, (1, 5)),
              new(Orientation.Vertical, (0, 4)),
              new(Orientation.Vertical, (2, 4)),
           });
    }

    [Test, TestCaseSource(nameof(GetNonExistingPathCases))]
    public void Calculates_no_path_over_walls_correctly(Point from, Point to, Wall[] walls)
    {
        _field.PlaceWalls(walls);
        Option<int> searchResult = _pathFinder.FindShortestPathLenght(from, to, _field);
        Assert.IsTrue(searchResult.IsEmpty);
    }
}

[TestFixture]
public class PathfinderTests
{
    private class DijkstraPathfinderTest : AbstractPathfinderTests
    {
        protected override IPathFinder CreatePathFinder()
        {
            return new DijkstraPathfinder();
        }
    }

    private class AStarPathfinderTest : AbstractPathfinderTests
    {
       protected override IPathFinder CreatePathFinder()
       {
          return new AStarPathfinder();
       }
    }
}