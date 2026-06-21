using Core.Roads.Behaviours;
using Entitas;
using UnityEngine;

namespace Core.Roads
{
  [Game] public class CrossroadView : IComponent { public Crossroad Value; }
  [Game] public class RoadView : IComponent { public Road Value;}
  [Game] public class GroundPoint : IComponent { public Vector3 Value; }
}