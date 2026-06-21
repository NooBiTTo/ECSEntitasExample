using GameFiles.Code.Common.Destruct;
using GameFiles.Code.Infrastructure.Systems;

namespace GameFiles.Code.Meta.Features.Simulation
{
  public sealed class ActualizationFeature : Feature
  {
    public ActualizationFeature(ISystemFactory systems)
    {
      Add(systems.Create<SimulationFeature>());
      Add(systems.Create<ProcessDestructedFeature>());
    }
  }
}