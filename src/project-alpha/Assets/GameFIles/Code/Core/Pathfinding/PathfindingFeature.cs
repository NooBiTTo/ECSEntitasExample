using Core.Pathfinding.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Pathfinding
{
    public sealed class PathfindingFeature : Feature
    {
        public PathfindingFeature(ISystemFactory systems)
        {
            Add(systems.Create<AddRoadSelectedCrewRoadMoverIdToCalculatePathRequestSystem>());
            Add(systems.Create<CreatePathForRoadMoverByRequestSystem>());
            Add(systems.Create<AddPathToRoadMoverSystem>());

            
            Add(systems.Create<CreatePathVisualByRequestSystem>());
            Add(systems.Create<AddPathToPathVisualSystem>());
            Add(systems.Create<BuildPathViewPointsSystem>());
            Add(systems.Create<UpdatePathViewPointsSystem>());
            Add(systems.Create<SyncPathViewActiveStateSystem>());
        }
    }
}