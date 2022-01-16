using AI;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

var summary = BenchmarkRunner.Run<PathfindingBenchmarks>();

[MemoryDiagnoser]
public class PathfindingBenchmarks
{
    private Field _field = new Field();
    private const int MaxDepth = 1;
    
    // [Benchmark]
    // public void CalculateMoveDijkstar()
    // {
    //     var ai = new MinimaxAi(new DijkstraPathfinder(), 0);
    //     ai.ProvideNextMove(PlayerNumber.First, _field);
    // }
    
    // [Benchmark]
    // public void CalculateMoveAStar()
    // {
    //     var ai = new MinimaxAi(new AStarPathfinder(), MaxDepth);
    //     ai.ProvideNextMove(PlayerNumber.First, _field);
    // }
    
    
    [Benchmark]
    public void CalculateMoveAStarAlphaBet()
    {
        var ai = new MinimaxWithAlphaBetAi(new AStarPathfinder(), MaxDepth);
        ai.ProvideNextMove(PlayerNumber.First, _field);
    }

    // [Benchmark]
    // public void CalculateMoveAStar2AlphaBet()
    // {
    //     var ai = new MinimaxWithAlphaBetAi(new AStarPathfinder2(), MaxDepth);
    //     ai.ProvideNextMove(PlayerNumber.First, _field);
    // }
}