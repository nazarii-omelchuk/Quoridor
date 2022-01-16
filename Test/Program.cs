using AI;
using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;
using Quoridor.Model.Util;

var maxSearchDepth = 1;
var pathfinder = new AStarPathfinder();
var ai = new MinimaxAi(pathfinder, maxSearchDepth);
var model = new QuoridorModel(pathfinder);


model.StartNewGame();

string input = 
    @"move E8
move E2
move E7
move E3
move E6
move E4
wall V6h
wall W1h
wall W4h
move D4
move E5
move D5
jump C5
move D6
move C4
move C6
wall T6h
move B6
wall S5v
move C6
wall U5v
wall U3h
wall S3v
move C5
wall U4h
move B5
move B4
jump B3
jump B2
jump B1
wall S1v
wall U1v
wall V3v
jump B3
wall T2v
jump B1";
List<string> movesString = input.Split('\n').ToList();
ApplyMoves(model, movesString);
var move = CalculateNextMove(model, ai);
Console.WriteLine(move);


void ApplyMoves(QuoridorModel model, List<string> moves)
{
    foreach (string move in moves)
    {
        PlayerNumber actorNumber = model.CurrentPlayer;
        OneOf<PlayerAction, Error> result =  Convertor.StringToPlayerAction(move, actorNumber);
        if (result.IsSecond)
            throw new Exception(result.GetSecond().Message);
        var action = result.GetFirst();
        Option<Error> applyResult = model.ApplyAction(action);
        if (applyResult.HasValue)
            throw new Exception(applyResult.Get().Message);
    }
}

PlayerAction CalculateNextMove(QuoridorModel model, IQuoridorAi ai)
{
    PlayerNumber playerNumber = model.CurrentPlayer;
    return ai.ProvideNextMove(playerNumber, model.Field);
}
