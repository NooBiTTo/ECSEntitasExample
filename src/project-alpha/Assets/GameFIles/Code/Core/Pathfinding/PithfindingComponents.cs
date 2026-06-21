using System.Collections.Generic;
using Core.Pathfinding.Behaviours;
using Core.Pathfinding.Pathfinding;
using Entitas;

namespace Core.Pathfinding
{
  [Game] public class GraphNodeComponent : IComponent { }
  [Game] public class GraphNodeID : IComponent { public string Value;}
  [Game] public class GraphEdgeComponent : IComponent { }
  [Game] public class GraphEdgeID : IComponent { public string Value; }
  [Game] public class GraphEdgeWeight : IComponent { public float Value; }
  [Game] public class GraphEdgeFromID : IComponent { public string Value;}
  [Game] public class GraphEdgeToID : IComponent { public string Value; }
  [Game] public class CalculatePathRequest : IComponent { }
  [Game] public class PathStartEdgeID : IComponent { public string Value; }
  [Game] public class PathEndEdgeID : IComponent { public string Value; }
  [Game] public class PathStartWeight : IComponent { public float Value; }
  [Game] public class PathEndWeight : IComponent { public float Value; }
  [Game] public class GraphPath : IComponent { }

  [Game] public class GraphPathVisual : IComponent { }
  [Game] public class GraphPathSegments : IComponent { public List<PathSegment> Value; }
  [Game] public class GraphPathViewComponent : IComponent { public PathView Value;}
  [Game] public class CreateGraphPathViewRequest : IComponent { }
}