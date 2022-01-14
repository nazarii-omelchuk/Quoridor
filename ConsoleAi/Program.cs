using AI;
using ConsoleAi;
using Quoridor.Model;
using Quoridor.Model.Entities;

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
var model = new QuoridorModel();
var controller = new Controller(model, botPlayerNumber);
const int maxSearchDepth = 0;
var bot = new QuoridorBot(botPlayerNumber, new MinimaxAi(maxSearchDepth));
bot.AttachToModel(model);
controller.Start();
