using Entitas;

namespace GameFiles.Code.Common
{
  [Game, Meta] public class Destructed : IComponent { }
  [Game] public class ViewPath : IComponent { public string Value; }
  [Game] public class SelfDestructTimer : IComponent { public float Value; }
  [Game] public class Radius : IComponent { public float Value; }
  
  [Game] public class Length : IComponent { public float Value; }
  [Game] public class Name : IComponent { public string Value; }
  [Game, Meta] public class ChangeRequest : IComponent { }
}