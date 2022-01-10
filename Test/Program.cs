using Quoridor.Model.Entities;

var field = new Field(new Player(PlayerNumber.First), new Player(PlayerNumber.Second));
var walls = new Wall[]
{
    new(Orientation.Horizontal, (1, 3)),
    new(Orientation.Horizontal, (1, 5)),
    new(Orientation.Vertical, (0, 4)),
    new(Orientation.Vertical, (0, 6)),
};
var placeResult = field.PlaceWalls(walls);
if (placeResult.IsError)
{
    foreach (var error in placeResult.GetErrorValue())
    {
        Console.WriteLine(error.Message);
    }
}
Console.WriteLine(field.ToString());