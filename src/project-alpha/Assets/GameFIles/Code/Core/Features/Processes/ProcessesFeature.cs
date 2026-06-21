using Core.Features.Processes.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Processes
{
    public sealed class ProcessesFeature : Feature
    {
        public ProcessesFeature(ISystemFactory systems)
        {
            Add(systems.Create<MarkProcessedEffectsSystem>());
        }
    }
}