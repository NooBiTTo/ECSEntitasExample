namespace Core.Pathfinding.Pathfinding
{
    public interface IGraphEdge
    {
        string From { get; set; }
        string To { get; set; }
        float Weight { get; set; }
        string Id { get; set; }
    }
}