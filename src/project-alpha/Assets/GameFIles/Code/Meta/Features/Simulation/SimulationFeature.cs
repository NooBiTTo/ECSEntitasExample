using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Meta.Features.Simulation.Systems;

namespace GameFiles.Code.Meta.Features.Simulation
{
  public sealed class SimulationFeature : Feature
  {
    public SimulationFeature(ISystemFactory systems)
    {
      Add(systems.Create<UpdateSimulationTimeSystem>());
    }
  }
}