namespace Quoridor.Model.Entities;

public class FieldCell
{
    //TODO maybe change to option
    public FieldCell? NeighbourUp { get; set; }
    public FieldCell? NeighbourRight { get; set; }
    public FieldCell? NeighbourDown { get; set; }
    public FieldCell? NeighbourLeft { get; set; }
    public IReadOnlyCollection<FieldCell> AccessibleNeighbours => _accessibleNeighbours.AsReadOnly();
    private readonly List<FieldCell> _accessibleNeighbours = new();
    public Point Coordinates { get; }

    public FieldCell(Point coordinates)
    {
        Coordinates = coordinates;
    }

    public void AddAccessibleNeighbour(FieldCell neighbour)
    {
        if (!_accessibleNeighbours.Contains(neighbour))
            _accessibleNeighbours.Add(neighbour);
    }

    public bool RemoveFromAccessibleNeighbours(FieldCell neighbour)
    {
        return _accessibleNeighbours.Remove(neighbour);
    }

    public bool HasAccessibleNeighbourAt(Direction direction) =>
        HasNeighbourAt(direction) &&
        AccessibleNeighbours.Contains(NeighbourAt(direction));

    public bool HasNeighbourAt(Direction direction)
    {
        FieldCell? neighbour = NeighbourAt(direction);
        return neighbour is not null;
    }

    public FieldCell? NeighbourAt(Direction direction)
    {
        return direction switch
        {
            Direction.Up => NeighbourUp,
            Direction.Right => NeighbourRight,
            Direction.Down => NeighbourDown,
            Direction.Left => NeighbourLeft
        };
    }
}