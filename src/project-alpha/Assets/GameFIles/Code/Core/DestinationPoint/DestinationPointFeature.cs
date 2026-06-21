using Core.DestinationPoint.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.DestinationPoint
{
  public class DestinationPointFeature : Feature
  {
    public DestinationPointFeature(ISystemFactory systems)
    {
      Add(systems.Create<CreateDestinationPointByRequestSystem>());
      Add(systems.Create<AddSelectedMoverIdToMoveDestinationPointRequestSystem>());
      Add(systems.Create<ProcessMoveDestinationPointByRequestSystem>());
      Add(systems.Create<SyncCrewDestinationPointActiveStateSystem>());
      Add(systems.Create<UpdateDestinationPointViewPositionSystem>());
      //
      // Add(systems.Create<DirectionalDeltaMoveSystem>());
      //
      // Add(systems.Create<UpdateFollowPositionSystem>());
      // Add(systems.Create<ReplacePositionToFollowedSystem>());
      //
      // Add(systems.Create<UpdateTransformPositionSystem>());
      // Add(systems.Create<RotateAlongDirectionSystem>());
      //
      // Add(systems.Create<RemoveMovementPointOnCloseSystem>());
    }
  }
}