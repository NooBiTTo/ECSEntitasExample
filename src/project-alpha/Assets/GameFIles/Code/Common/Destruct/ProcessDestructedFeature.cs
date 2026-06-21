using GameFiles.Code.Common.Destruct.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace GameFiles.Code.Common.Destruct
{
  public sealed class ProcessDestructedFeature : Feature
  {
    public ProcessDestructedFeature(ISystemFactory systems)
    {
      Add(systems.Create<SelfDestructTimerSystem>());
      Add(systems.Create<MarkDestructedLinkedEntitiesSystem>());
      
      Add(systems.Create<CleanupMetaDestructedSystem>());
      
      Add(systems.Create<CleanupGameDestructedViewSystem>());
      Add(systems.Create<CleanupGameDestructedSystem>());
    }
  }
}