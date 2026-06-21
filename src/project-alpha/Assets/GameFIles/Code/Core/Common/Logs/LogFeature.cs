using Core.Common.Logs.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Common.Logs
{
    public sealed class LogFeature : Feature
    {
        public LogFeature(ISystemFactory systems)
        {
            Add(systems.Create<LogValueSystem>());
        }
    }
}