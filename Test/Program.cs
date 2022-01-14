using AI;
using Quoridor.Model.Entities;

Field field = new Field();
var ai = new MinimaxAi(0);
Console.WriteLine(ai.ProvideNextMove(PlayerNumber.First, field));