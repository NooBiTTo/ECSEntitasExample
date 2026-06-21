using Entitas;
using Entitas.CodeGeneration.Attributes;

namespace Core.Features.IngameTime
{
  [Game][Unique] public class IngameDeltaTime : IComponent { public float Value; }
  [Game][Unique] public class IngameTime : IComponent { public float Value; }
  [Game][Unique] public class IngameTimeScale : IComponent { public float Value; }
  [Game] public class ChangeIngameTimeScale : IComponent { public float Value; }
}