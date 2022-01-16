using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace ConsoleUtil;

public static class Convertor
{
    private static readonly Dictionary<int, string> CellXToLetter = new()
    {
        {0, "A"}, {1, "B"}, {2, "C"}, {3, "D"}, {4, "E"}, {5, "F"}, {6, "G"}, {7, "H"}, {8, "I"}
    };

    public static string CellPositionToString(Point cellPosition)
    {
        string x = CellXToLetter[cellPosition.X];
        // for user numbers start from 1, not 0
        string y = (cellPosition.Y + 1).ToString();
        return $"{x}{y}";
    }

    private static readonly Dictionary<int, string> WallXToLetter = new()
    {
        {0, "S"}, {1, "T"}, {2, "U"}, {3, "V"}, {4, "W"}, {5, "X"}, {6, "Y"}, {7, "Z"}
    };

    public static string WallToString(Wall wall)
    {
        string x = WallXToLetter[wall.Position.X];
        // for user numbers start from 1, not 0
        string y = (wall.Position.Y + 1).ToString();
        string orientation = wall.Orientation is Orientation.Horizontal
            ? "h"
            : "v";
        return $"{x}{y}{orientation}";
    }
    
    
    private const int CellCoordinatesLenght = 2;
    private static readonly Dictionary<string, int> CellXLetterToNumber = new()
    {
        {"A", 0}, {"B", 1}, {"C", 2}, {"D", 3}, {"E", 4}, {"F", 5}, {"G", 6}, {"H", 7}, {"I", 8}

    };
    public static Option<Point> StringCellToPoint(string stringCell)
    {
        if (stringCell.Length is not CellCoordinatesLenght)
            return Option<Point>.None;
        var stringX = stringCell[0].ToString();
        var stringY = stringCell[1].ToString();
        int x;
        if (!CellXLetterToNumber.TryGetValue(stringX, out x))
            return Option<Point>.None;
        int y;
        if (!int.TryParse(stringY, out y))
            return Option<Point>.None;
        //conversion to indexation from 0
        y--;
        return new Point(x, y);
    }


    private const int WallCoordinatesLenght = 3;
    private static readonly Dictionary<string, int> WallStringXToNumber = new()
    {
        {"S", 0}, {"T", 1}, {"U", 2}, {"V", 3}, {"W", 4}, {"X", 5}, {"Y", 6}, {"Z", 7}
    };
    public static Option<Wall> StringWallToWall(string stringWall)
    {
        if (stringWall.Length is not WallCoordinatesLenght)
            return Option<Wall>.None;
        string stringX = stringWall[0].ToString();
        string stringY = stringWall[1].ToString();
        string stringOrientation = stringWall[2].ToString();
        int x, y;
        Orientation wallOrientation;
        if (!WallStringXToNumber.TryGetValue(stringX, out x))
            return Option<Wall>.None;
        if (!int.TryParse(stringY, out y))
            return Option<Wall>.None;
        //conversion to indexation from 0
        y--;
        if (stringOrientation is "H")
            wallOrientation = Orientation.Horizontal;
        else if (stringOrientation is "V")
            wallOrientation = Orientation.Vertical;
        else
            return Option<Wall>.None;
        return new Wall(wallOrientation, (x, y));
    }

    public static OneOf<PlayerAction, Error> StringToPlayerAction(string stringCommand, PlayerNumber actor)
    {
        if (stringCommand.StartsWith("move"))
            return ParseMoveAction(stringCommand, actor);
        if (stringCommand.StartsWith("jump"))
            return ParseJumpAction(stringCommand, actor);
        if (stringCommand.StartsWith("wall"))
            return ParsePlaceWallAction(stringCommand, actor);
        return new Error("Invalid command");

        OneOf<PlayerAction, Error> ParseMoveAction(string command, PlayerNumber actor)
        {
            command = command.Substring("move".Length)
                .TrimStart()
                .ToUpper();
            if (!command.Any())
                return new Error("No coordinates provided");
            Option<Point> newPosition = StringCellToPoint(command);
            if (newPosition.IsEmpty)
                return new Error("Incorrect point format");
            return new MovePlayer(actor, newPosition.Get());
        }

        OneOf<PlayerAction, Error> ParseJumpAction(string command, PlayerNumber actor)
        {
            command = command.Substring("jump".Length)
                .TrimStart()
                .ToUpper();
            if (!command.Any())
                return new Error("No coordinates provided");
            Option<Point> newPosition = StringCellToPoint(command);
            if (newPosition.IsEmpty)
                return new Error("Incorrect point format");
            return new JumpPlayer(actor, newPosition.Get());
        }

        OneOf<PlayerAction, Error> ParsePlaceWallAction(string command, PlayerNumber actor)
        {
            command = command.Substring("wall".Length)
                .TrimStart()
                .ToUpper();
            if (!command.Any())
                return new Error("No coordinates provided");
            Option<Wall> wall = StringWallToWall(command);
            if (wall.IsEmpty)
                return new Error("Incorrect wall format");
            return new PlaceWall(actor, wall.Get());
        }
    }

    public static string PlayerActionToString(PlayerAction action)
    {
        return action switch
        {
            MovePlayer movePlayer => $"move {CellPositionToString(movePlayer.NewPosition)}",
            JumpPlayer jumpPlayer => $"jump {CellPositionToString(jumpPlayer.NewPosition)}",
            PlaceWall placeWall => $"wall {WallToString(placeWall.NewWall)}"
        };
    }
}