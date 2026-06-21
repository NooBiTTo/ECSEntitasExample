using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Infrastructure.View.Systems;

namespace GameFiles.Code.Infrastructure.View
{
  public sealed class BindViewFeature : Feature
  {
    public BindViewFeature(ISystemFactory systems)
    {
      Add(systems.Create<BindEntityViewFromPathSystem>());
      Add(systems.Create<BindEntityViewFromPrefabSystem>());
    }
  }
}