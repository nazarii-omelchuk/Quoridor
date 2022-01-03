using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Quoridor.Model.Entities;

namespace ModelTest;

public class FieldTests
{
    private Field _field;
    [SetUp]
    public void Setup()
    {
        var player1 = new Player(PlayerNumber.First);
        var player2 = new Player(PlayerNumber.Second);
        _field = new Field(player1, player2);
    }

    private static readonly Point[] PointsOutOfField = {
        new(-99, -99),
        new(-1, -1),
        new(-1, 0),
        new(0, -1),
        new(99, 99),
        new(9, 9),
        new(5, 9),
        new(9, 5)
    };

    [Test]
    public void Cant_move_player_to_incorrect_position(
        [Values(PlayerNumber.First, PlayerNumber.Second)] PlayerNumber playerNumber, 
        [ValueSourceAttribute(nameof(PointsOutOfField))] Point position)
    {
        Assert.IsTrue(_field.MovePlayer(playerNumber, position).IsError);
    }

    private static readonly IEnumerable<Point> FieldPoints = 
        from i in Enumerable.Range(0, Field.Width) 
        from j in Enumerable.Range(0, Field.Height) 
        select new Point(i, j);
    
    [Test]
    public void Can_move_player_to_correct_position(
        [Values(PlayerNumber.First, PlayerNumber.Second)] PlayerNumber playerNumber,
        [ValueSourceAttribute(nameof(FieldPoints))] Point position)
    {
        if (position == _field.Player1.Position || position == _field.Player2.Position)
            Assert.Pass();
        Assert.IsTrue(_field.MovePlayer(playerNumber, position).IsOk);
    }

    private static readonly Point[] PlayersStartPositions = { new(4, 8), new(4, 0)};
    [Test]
    public void Cant_move_player_to_taken_position(
        [Values(PlayerNumber.First, PlayerNumber.Second)] PlayerNumber playerNumber, 
        [ValueSourceAttribute(nameof(PlayersStartPositions))] Point newPosition)
    {
        Assert.IsTrue(_field.MovePlayer(playerNumber, newPosition).IsError);
    }

    [Test]
    public void Cant_place_wall_to_incorrect_position(
        [Values(Orientation.Horizontal, Orientation.Vertical)] Orientation wallOrientation,
        [ValueSourceAttribute(nameof(PointsOutOfField))] Point position)
    {
        Assert.IsTrue(_field.PlaceWall(new Wall(wallOrientation, position)).IsError);
    }
    
    private static readonly Wall[] WalidWalls =
    {
        new(Orientation.Horizontal, new Point(5, 0)),
        new(Orientation.Vertical, new Point(7, 7)),
        new(Orientation.Horizontal, new Point(0, 0)),
        new(Orientation.Vertical, new Point(3, 4))
    };
    [Test]
    public void Can_place_wall_to_correct_position(
        [ValueSourceAttribute(nameof(WalidWalls))] Wall wall)
    {
        Assert.IsTrue(_field.PlaceWall(wall).IsOk);
    }

    private static readonly Point[] FreePositionsOnField = {
        new(1, 1),
        new(5, 5),
        new(3, 3),
        new(8, 3)
    };
    [Test]
    public void Player_position_is_assigned_correctly(
        [Values(PlayerNumber.First, PlayerNumber.Second)]
        PlayerNumber playerNumber,
        
        [ValueSourceAttribute(nameof(FreePositionsOnField))]
        Point position)
    {
        _field.MovePlayer(playerNumber, position);
        Assert.AreEqual(_field.GetPlayer(playerNumber).Position, position);
    }
}
