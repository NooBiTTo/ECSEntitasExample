using Entitas;
using GameFiles.Code.Infrastructure.View;

namespace GameFiles.Code.Common
{
  [Game] public class View : IComponent { public IEntityView Value; }
  [Game] public class ViewPrefab : IComponent { public EntityBehaviour Value; }
}