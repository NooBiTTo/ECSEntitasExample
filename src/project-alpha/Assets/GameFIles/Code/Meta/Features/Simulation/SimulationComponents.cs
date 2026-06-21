using Entitas;
using GameFiles.Code.Progress;

namespace GameFiles.Code.Meta.Features.Simulation
{
  [Meta] public class Tick : IComponent { public float Value; }
  [Meta] public class Duration : ISavedComponent { public float Value; }
}