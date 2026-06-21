using Entitas;

namespace Core.Crew
{
  [Game] public class SelectRequest : IComponent { }
  [Game] public class DeselectRequest : IComponent { }
  [Game] public class SelectableObject : IComponent { }
  [Game] public class SelectableObjectId : IComponent { public int Value; }
}