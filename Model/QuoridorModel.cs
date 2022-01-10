using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;
using Quoridor.Model.Util;

namespace Quoridor.Model;


public class GameIsNotGoingError : Error
{
    public GameIsNotGoingError() : base("Game is not going now") { }
}

public class NotThisPlayerTurn : Error
{
    public NotThisPlayerTurn(PlayerNumber playerNumber) : base($"It is not {playerNumber} turn") { }
}

public class QuoridorModel
{
    public Player Player1 { get; private set; }
    public Player Player2 { get; private set; }
    public Field Field { get; private set; }
    private IPathFinder _pathFinder;
    public PlayerNumber CurrentPlayer { get; private set; }
    private bool _gameIsGoing = false;

    public Action<Field> GameStartedEvent;
    public Action GameEndedEvent;
    public Action<PlayerNumber> PlayerWonEvent;
    public Action<PlayerAction, Field> PlayerDidSomethingEvent;

    private static readonly List<Point> Player1WinPositions = new()
    {
        (0, 0), (1, 0), (2, 0), (3, 0), (4, 0), (5, 0), (6, 0), (7, 0), (8, 0)
    };
    
    private static readonly List<Point> Player2WinPositions = new()
    {
        (0, 8), (1, 8), (2, 8), (3, 8), (4, 8), (5, 8), (6, 8), (7, 8), (8, 8)
    };
    
    public QuoridorModel()
    {
    }

    public void StartNewGame()
    {
        if (_gameIsGoing)
            EndGame();
        Player1 = new Player(PlayerNumber.First);
        Player2 = new Player(PlayerNumber.Second);
        Field = new Field(Player1, Player2);
        _pathFinder = new DijkstraPathfinder(Field);
        CurrentPlayer = PlayerNumber.First;
        _gameIsGoing = true;
        GameStartedEvent.Invoke(Field);
    }

    public void EndGame()
    {
        if (!_gameIsGoing) return;
        _gameIsGoing = false;
        GameEndedEvent.Invoke();
    }

    public Option<Error> MovePlayer(PlayerNumber playerNumber, Point newPosition)
    {
        if (!_gameIsGoing)
            return new GameIsNotGoingError();
        if (playerNumber != CurrentPlayer)
            return new NotThisPlayerTurn(playerNumber);
        if (!IsValidMove(newPosition))
            return new Error($"Can't move player to ${newPosition}");
        var moveResult = Field.MovePlayer(playerNumber, newPosition);
        if (moveResult.IsError)
            return moveResult.GetErrorValue();

        CurrentPlayer = CurrentPlayer.Opposite();
        PlayerDidSomethingEvent.Invoke(new MovePlayer(playerNumber, newPosition), Field);
        if (IsOnWinPosition(Field.GetPlayer(playerNumber)))
            HandlePlayerWin(winner: playerNumber);

        return Option<Error>.None;
        
        bool IsValidMove(Point move) =>
            CalculateAvailableMovePositions(playerNumber).Contains(move);
    }

    public IEnumerable<Point> CalculateAvailableMovePositions(PlayerNumber playerNumber)
    {
        var player = Field.GetPlayer(playerNumber);
        return Field
            .CellAt(player.Position)
            .AccessibleNeighbours
            .Select(neighbour => neighbour.Coordinates);
    }
    
    public Option<Error> JumpPlayer(PlayerNumber playerNumber, Point newPosition)
    {
        if (!_gameIsGoing)
            return new GameIsNotGoingError();
        if (playerNumber != CurrentPlayer)
            return new NotThisPlayerTurn(playerNumber);
        if (!IsValidJump(newPosition))
            return new Error($"Can't move player to ${newPosition}");
        var jumpResult = Field.MovePlayer(playerNumber, newPosition);
        if (jumpResult.IsError)
            return jumpResult.GetErrorValue();

        CurrentPlayer = CurrentPlayer.Opposite();
        PlayerDidSomethingEvent.Invoke(new JumpPlayer(playerNumber, newPosition), Field);
        if (IsOnWinPosition(Field.GetPlayer(playerNumber)))
            HandlePlayerWin(winner:playerNumber);
        
        return Option<Error>.None;
        
        bool IsValidJump(Point jumpPosition) =>
            GetPositionsAvailableForJump(playerNumber).Contains(jumpPosition);
    }

    //TODO rewrite to make less ugly
    public IEnumerable<Point> GetPositionsAvailableForJump(PlayerNumber playerNumber)
    {
        var player = Field.GetPlayer(playerNumber);
        var opponent = Field.GetPlayer(playerNumber.Opposite());
        var playerCell = Field.CellAt(player.Position);
        var opponentCell = Field.CellAt(opponent.Position);
        // If opponent is not near player jump is impossible
        if (!playerCell.AccessibleNeighbours.Contains(opponentCell))
            return Enumerable.Empty<Point>();
        
        Direction directionToOpponent = GetDirectionToOpponent(player, opponent);
        var jumpPositions = new List<Point>();
        if (opponentCell.HasAccessibleNeighbourAt(directionToOpponent))
        {
            FieldCell cellBehindOpponent = opponentCell.NeighbourAt(directionToOpponent);
            jumpPositions.Add(cellBehindOpponent.Coordinates);
            return jumpPositions;
        }
        if (directionToOpponent is Direction.Down or Direction.Up)
        {
            if (opponentCell.HasAccessibleNeighbourAt(Direction.Right))
                jumpPositions.Add(opponentCell.NeighbourRight.Coordinates);
            if (opponentCell.HasAccessibleNeighbourAt(Direction.Left))
                jumpPositions.Add(opponentCell.NeighbourLeft.Coordinates);
        }
        else
        {
            if (opponentCell.HasAccessibleNeighbourAt(Direction.Up))
                jumpPositions.Add(opponentCell.NeighbourUp.Coordinates);
            if (opponentCell.HasAccessibleNeighbourAt(Direction.Down))
                jumpPositions.Add(opponentCell.NeighbourDown.Coordinates);
        }

        return jumpPositions;

        // Return opponent direction when players is standing near each other
        Direction GetDirectionToOpponent(Player player, Player opponent)
        {
            if (player.Position.Y < opponent.Position.Y)
                return Direction.Down;
            if (player.Position.X < opponent.Position.X)
                return Direction.Right;
            if (player.Position.Y > opponent.Position.Y)
                return Direction.Up;
            return Direction.Left;
        }
    }

    public Option<Error> PlaceWall(PlayerNumber placingPlayerNumber, Wall newWall)
    {
        if (!_gameIsGoing)
            return new GameIsNotGoingError();
        if (placingPlayerNumber != CurrentPlayer)
            return new NotThisPlayerTurn(placingPlayerNumber);
        var player = Field.GetPlayer(placingPlayerNumber);
        if (!player.HasWalls())
            return new Error("Player has no walls to place");
        Result<Error> placementResult = Field.PlaceWall(newWall);
        if (placementResult.IsError)
            return placementResult.GetErrorValue();

        if (WayToWinIsClosedForPlayer(PlayerNumber.First) || WayToWinIsClosedForPlayer(PlayerNumber.Second))
        {
            Field.RemoveWall(newWall);
            return new Error("New wall blocks way for one of player");
        }

        CurrentPlayer = CurrentPlayer.Opposite();
        player.DecreaseWallAmount();
        PlayerDidSomethingEvent.Invoke(new PlaceWall(placingPlayerNumber, newWall), Field);
        return Option<Error>.None;

        bool WayToWinIsClosedForPlayer(PlayerNumber playerNumber)
        {
            Point playerPosition = Field.GetPlayer(playerNumber).Position;
            var winPositions = playerNumber is PlayerNumber.First 
                ? Player1WinPositions 
                : Player2WinPositions;
            return !_pathFinder.PathToAnyExists(from: playerPosition, destinations: winPositions);
        }
    }

    private bool IsOnWinPosition(Player player)
    {
        var playerWinPositions = player.Number is PlayerNumber.First
            ? Player1WinPositions
            : Player2WinPositions;
        return playerWinPositions.Contains(player.Position);
    }

    private void HandlePlayerWin(PlayerNumber winner)
    {
        PlayerWonEvent.Invoke(winner);
        EndGame();
    }
}