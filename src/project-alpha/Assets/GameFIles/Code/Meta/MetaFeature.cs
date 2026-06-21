using GameFiles.Code.Common.Scenes.Systems;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Meta.Features.Simulation.Systems;
using GameFiles.Code.Progress;

namespace GameFiles.Code.Meta
{
  public class MetaFeature : Feature
  {
    public MetaFeature(ISystemFactory systems)
    {
      Add(systems.Create<ChangeSceneByRequestSystem>());
      
      Add(systems.Create<EmitTickSystem, float>(MetaConstants.SimulationTickSeconds));
      
      Add(systems.Create<PeriodicallySaveProgressSystem, float>(MetaConstants.SaveProgressPeriodSeconds));
      
      Add(systems.Create<CleanupTickSystem>());
    }
  }
}