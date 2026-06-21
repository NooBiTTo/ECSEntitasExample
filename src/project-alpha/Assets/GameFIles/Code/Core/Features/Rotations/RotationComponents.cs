using Entitas;
using UnityEngine;

namespace Core.Features.Rotations
{
    [Game] public class RotationValue : IComponent { public Quaternion Value; }
    [Game] public class RotatingAvailable : IComponent { }
}