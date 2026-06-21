using Core.Features.Lifetime.Systems;
using Core.Features.Lifetime.Systems.Logs;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Lifetime
{
  public sealed class DeathFeature : Feature
  {
    public DeathFeature(ISystemFactory systems)
    {
      Add(systems.Create<__MarkDeadLogSystem>());
      Add(systems.Create<MarkDeadSystem>());
    }
  }
}