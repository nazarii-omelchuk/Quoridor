using AI;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

var summary = BenchmarkRunner.Run<Benchmark>();

// var ai = new MinimaxAi(new AStarPathfinder(), 0);
// ai.ProvideNextMove(PlayerNumber.First, new Field());

public class Benchmark
{
    private Field _field = new Field();
    
    [Benchmark]
    public void CalculateMoveDijkstar()
    {
        var ai = new MinimaxAi(new DijkstraPathfinder(), 0);
        ai.ProvideNextMove(PlayerNumber.First, _field);
    }
    
    [Benchmark]
    public void CalculateMoveAStar()
    {
        var ai = new MinimaxAi(new AStarPathfinder(), 0);
        ai.ProvideNextMove(PlayerNumber.First, _field);
    }
}