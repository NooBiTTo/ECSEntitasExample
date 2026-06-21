using Core.Features.Cooldowns.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Cooldowns
{
    public sealed class CooldownsFeature : Feature
    {
        public CooldownsFeature(ISystemFactory systems)
        {
            Add(systems.Create<CooldownSystem>());
        }
    }
}