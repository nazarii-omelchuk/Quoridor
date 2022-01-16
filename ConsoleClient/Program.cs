using AI;
using ConsoleClient;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

Console.Clear();

const string greetingMessage =
     "Welcome to Quoridor Game!\n" +
     "Enter 'bot' if you want to play against bot\n" +
     "Enter 'player' if you want to play against player\n" +
     "Enter 'exit' to exit\n";
Console.Write(greetingMessage);
string? userInput;
while ((userInput = Console.ReadLine()) is not ("player" or "bot"))
{
     if (userInput is null or "exit") break;
     Console.WriteLine("Enter 'bot' or 'player' or 'exit'");
}
var model = new QuoridorModel(new AStarPathfinder());

if (userInput is "player")
{
     var controller = new Controller(model, isInSinglePlayerMode:false);
     var view = controller.View;
     model.StartNewGame();
     view.Start();
}
else if (userInput is "bot")
{
     Console.WriteLine("Enter 'first' or 'second' depending who you want to play");
     string? input;
     while ((input = Console.ReadLine()) is not ("first" or "second"))
     {
          if (input is null) return;
          Console.WriteLine("Enter 'first' or 'second'");
     }

     PlayerNumber playerNumber = input is "first" ? PlayerNumber.First : PlayerNumber.Second;
     var controller = new Controller(model, isInSinglePlayerMode:true, playerNumber);
     var view = controller.View;
     const int maxSearchDepth = 0;
     QuoridorBot bot = new QuoridorBot(playerNumber.Opposite(), new DumbAi(new AStarPathfinder()));
     bot.AttachToModel(model);
     model.StartNewGame();
     view.Start();
}
