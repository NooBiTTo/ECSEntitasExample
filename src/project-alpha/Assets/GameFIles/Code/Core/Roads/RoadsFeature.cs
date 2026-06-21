using Core.Roads.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Roads
{
    public sealed class RoadsFeature : Feature
    {
        public RoadsFeature(ISystemFactory systems)
        {
            Add(systems.Create<CreateGroundPointSystem>());//TODO should not be here
            Add(systems.Create<CreateDestinationPointForGroundPointSystem>());//TODO should not be here
        }
    }
}