using Entitas;
using Entitas.CodeGeneration.Attributes;
using GameFiles.Code.Progress;

namespace Core.Common
{
  [Game, Meta] public class Id : IComponent { [PrimaryEntityIndex] public int Value; }
  [Game, Meta] public class Guid : ISavedComponent { [PrimaryEntityIndex] public string Value; }
  [Game] public class EntityLink : IComponent { [EntityIndex] public int Value; }
  [Game] public class Active : IComponent { }
  [Game] public class Inactive : IComponent { }
  [Game] public class Selected : IComponent { }
}