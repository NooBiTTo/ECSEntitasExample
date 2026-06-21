using Core.Features.GameSpeed.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.GameSpeed
{
    public sealed class GameSpeedFeature : Feature
    {
        public GameSpeedFeature(ISystemFactory systems)
        {
            Add(systems.Create<ChangeGameSpeedByRequestSystem>());
        }
    }
}