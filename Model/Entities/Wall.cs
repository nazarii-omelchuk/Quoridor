namespace Quoridor.Model.Entities;

public enum Orientation
{
    Vertical,
    Horizontal
}

public record Wall(Orientation Orientation, Point Position);