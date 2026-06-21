using Core.Features.IngameTime.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.IngameTime
{
    public sealed class IngameTimeFeature : Feature
    {
        public IngameTimeFeature(ISystemFactory systems)
        {
            Add(systems.Create<UpdateIngameDeltaTimeSystem>());
            Add(systems.Create<UpdateIngameTimeSystem>());
            Add(systems.Create<UpdateIngameTimeReactiveSystem>());
            
            Add(systems.Create<ChangeIngameTimeScaleByRequestSystem>());
        }
    }
}