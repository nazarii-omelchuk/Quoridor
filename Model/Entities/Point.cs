namespace Quoridor.Model.Entities;

public record struct Point(int X, int Y)
{
    public Point Up() => Shift(0, -1);
    public Point Right() => Shift(1, 0);
    public Point Down() => Shift(0, 1);
    public Point Left() => Shift(-1, 0);

    public Point Shift(int xOffset, int yOffset)
    {
        return new Point(this.X + xOffset, this.Y + yOffset);
    }

    public static implicit operator Point((int x, int y) value) =>
        new Point(value.x, value.y);
}