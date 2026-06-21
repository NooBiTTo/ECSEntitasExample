using Core.DestinationPoint.Behaviours;
using Core.Roads.Behaviours;
using Entitas;

namespace Core.DestinationPoint
{
  [Game] public class DestinationPoint : IComponent { }
  [Game] public class DestinationPointViewComponent : IComponent { public DestinationPointView Value; }
  [Game] public class CreateDestinationPointViewRequest : IComponent { }
  [Game] public class MoveDestinationPointRequest : IComponent { }
}