using ConsoleClient;
using Quoridor.Model;

var model = new QuoridorModel();
var controller = new Controller(model);
var view = controller.View;
Console.Clear();
view.Start();