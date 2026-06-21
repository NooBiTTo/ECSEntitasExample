using Entitas;
using Entitas.CodeGeneration.Attributes;

namespace Core.Features.GameSpeed
{
  [Game][Unique] public class GameSpeed : IComponent { public EGameSpeed Value; }
  [Game] public class ChangeGameSpeed : IComponent { public EGameSpeed Value; }
}