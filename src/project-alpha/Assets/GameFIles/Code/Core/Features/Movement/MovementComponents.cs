using Entitas;
using UnityEngine;

namespace Core.Features.Movement
{
  [Game] public class Speed : IComponent { public float Value; }
  [Game] public class FollowPosition : IComponent { public Vector3 Value; }
  [Game] public class FollowPositionOffset : IComponent { public Vector3 Value; }
  [Game] public class TargetId : IComponent { public int Value; }
  [Game] public class Direction : IComponent { public Vector2 Value; }
  [Game] public class Moving : IComponent { }
  [Game] public class TurnedAlongDirection : IComponent { }
  [Game] public class RotationAlignedAlongDirection : IComponent { }
  [Game] public class MovementAvailable : IComponent { }
  [Game] public class MovementPoint : IComponent { public Vector2 Value; }
  [Game] public class SyncWorldPositionWithTransform : IComponent { }
  
  [Game] public class RoadMover : IComponent { }
  [Game] public class RoadMoverId : IComponent { public int Value; }
  
  [Game] public class MoveRoadMoverRequest : IComponent { }
  [Game] public class PositionUpdatedFlag : IComponent { }
}