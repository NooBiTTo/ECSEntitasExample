using UnityEngine;

namespace Core.Pathfinding.Pathfinding
{
    public interface IGraphNode
    {
        string Id { get; set; }
        Vector3 Position { get; set; }
    }
}