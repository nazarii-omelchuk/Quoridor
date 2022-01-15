using AI;
using ConsoleClient;
using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

// var pathfinder = new AStarPathfinder();
// var model = new QuoridorModel(pathfinder);
// var ai = new MinimaxAi(pathfinder, 0);
// model.StartNewGame();
//
// model.PlaceWall(PlayerNumber.First, new Wall(Orientation.Vertical, (2, 7)));
// model.MovePlayer(PlayerNumber.Second, (3, 0));
// model.MovePlayer(PlayerNumber.First, (4, 7));
// model.PlaceWall(PlayerNumber.Second, new Wall(Orientation.Horizontal, (2, 0)));
// model.PlaceWall(PlayerNumber.First, new Wall(Orientation.Vertical, (3, 7)));
// model.PlaceWall(PlayerNumber.Second, new Wall(Orientation.Horizontal, (2, 1)));
// model.PlaceWall(PlayerNumber.First, new Wall(Orientation.Vertical, (4, 7)));
// Console.WriteLine(View.FieldToString(model.Field));
// Console.WriteLine(Convertor.PlayerActionToString(ai.ProvideNextMove(PlayerNumber.Second, model.Field)));
// Console.WriteLine();
//
// String[] commands = new[]
// {
//     "wall U8v",
//     "move D1",
//     "move E8",
//     "wall U1H",
//     "wall V8v",
//     "wall U2H",
//     "wall W8v",
//     "wall U1H"
// };
// PlayerNumber playerNumber = PlayerNumber.First;
// foreach (var command in commands)
// {
//     Console.WriteLine(Convertor.StringToPlayerAction(command, playerNumber).GetFirst());
//     playerNumber = playerNumber.Opposite();
// }
// // var result = model.PlaceWall(PlayerNumber.Second, new Wall(Orientation.Horizontal, (2, 0)));
// // if (result.HasValue)
//     // Console.WriteLine(result.Get().Message);
//
// // var field = new Field();
// // field.PlaceWall(new Wall(Orientation.Vertical, (2, 0)));
// // field.PlaceWall(new Wall(Orientation.Vertical, (3, 0)));
// // field.PlaceWall(new Wall(Orientation.Horizontal, (4, 1)));
// // field.MovePlayer(PlayerNumber.First, (4, 2));
// // foreach (var action in QuoridorModel.CalculateAvailableMovePositions(PlayerNumber.First, field))
// // {
// //     Console.WriteLine(action);
// // }
// // Console.WriteLine(field.ToString());

var ai = new MinimaxWithAlphaBetAi(new AStarPathfinder(), 3);
ai.ProvideNextMove(PlayerNumber.First, new Field());