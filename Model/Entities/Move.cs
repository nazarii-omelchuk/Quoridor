namespace Quoridor.Model.Entities;

public abstract record PlayerAction(PlayerNumber ActorNumber);

public sealed record MovePlayer(PlayerNumber ActorNumber, Point NewPosition) : PlayerAction(ActorNumber);

public sealed record JumpPlayer(PlayerNumber ActorNumber, Point NewPosition) : PlayerAction(ActorNumber);

public sealed record PlaceWall(PlayerNumber ActorNumber, Wall NewWall) : PlayerAction(ActorNumber);