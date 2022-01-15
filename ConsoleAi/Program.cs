using AI;
using ConsoleAi;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

string? input = Console.ReadLine();
if (input is null)
    return;

PlayerNumber botPlayerNumber;
if (input is "white")
    botPlayerNumber = PlayerNumber.First;
else if (input is "black")
    botPlayerNumber = PlayerNumber.Second;
else
    throw new InvalidOperationException("Must enter only 'white' or 'black'");
var model = new QuoridorModel(new AStarPathfinder());
var controller = new Controller(model, botPlayerNumber);
const int maxSearchDepth = 2;
var bot = new QuoridorBot(botPlayerNumber, new MinimaxWithAlphaBetAi(new AStarPathfinder(), maxSearchDepth));
bot.AttachToModel(model);
controller.Start();
