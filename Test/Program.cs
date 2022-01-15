using AI;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

var ai = new MinimaxAi(new AStarPathfinder(), 1);
ai.ProvideNextMove(PlayerNumber.First, new Field());