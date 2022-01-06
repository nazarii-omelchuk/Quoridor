namespace Quoridor.Model.Entities;

public class FieldCell
{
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
}