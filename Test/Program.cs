using AI;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

var ai = new MinimaxAi(new AStarPathfinder(), 0);
ai.ProvideNextMove(PlayerNumber.First, new Field());