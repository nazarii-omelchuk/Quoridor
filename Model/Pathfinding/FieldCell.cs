using Quoridor.Model.Entities;

namespace Quoridor.Model.Pathfinding;

public class FieldCell
{
    public FieldCell(Point Position, bool WayUpExists, bool WayRightExist, bool WayDownExists, bool WayLeftExists)
    {
        this.Position = Position;
        this.WayUpExists = WayUpExists;
        this.WayRightExist = WayRightExist;
        this.WayDownExists = WayDownExists;
        this.WayLeftExists = WayLeftExists;
    }

    public Point Position { get; init; }
    public bool WayUpExists { get; set; }
    public bool WayRightExist { get; set; }
    public bool WayDownExists { get; set; }
    public bool WayLeftExists { get; set; }
}
