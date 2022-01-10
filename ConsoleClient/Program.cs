using ConsoleClient;
using Quoridor.Model;

var model = new QuoridorModel();
var controller = new Controller(model);
var view = controller.View;
Console.Clear();

const string greetingMessage =
     "Welcome to Quoridor Game!\n" +
     "Enter 'bot' if you want to play against bot\n" +
     "Enter 'player' if you want to play against player\n";
Console.Write(greetingMessage);
string? userInput;
while ((userInput = Console.ReadLine()) is not ("player" or "bot"))
{
     if (userInput is null) break;
     Console.WriteLine("Enter 'bot' or 'player'");
}

if (userInput is "player")
{
     model.StartNewGame();
     view.Start();
}
else if (userInput is "bot")
     throw new NotImplementedException();