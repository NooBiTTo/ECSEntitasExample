using Core.Crew.Behaviours;
using Core.Roads.Behaviours;
using Entitas;
using GameFiles.Code.Progress;

namespace Core.Crew
{
  [Game] public class Crew : IComponent { }
  [Game] public class CrewAvatarVisual : IComponent { }
  [Game] public class CrewAvatarComponent : IComponent { public CrewAvatar Value;}
  [Game] public class CrewGUID : ISavedComponent { public string Value;}
  [Game] public class CrewRadioCode : ISavedComponent { public string Value;}
  [Game] public class CrewAvatarID : IComponent { public int Value;}
  [Game] public class CreateAvatarVisualRequest : IComponent { }
  [Game] public class AttachAvatarToCrewRequest : IComponent { }
}