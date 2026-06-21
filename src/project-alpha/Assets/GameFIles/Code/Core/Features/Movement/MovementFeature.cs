using Core.Features.Movement.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Movement
{
  public class MovementFeature : Feature
  {
    public MovementFeature(ISystemFactory systems)
    {
      //Add(systems.Create<UpdatePositionByDifferenceWithTransformSystem>());
      //Add(systems.Create<DirectionalDeltaMoveSystem>());
      //Add(systems.Create<UpdateFollowPositionSystem>());
      //Add(systems.Create<ReplacePositionToFollowedSystem>());

      Add(systems.Create<UpdateRoadMoverPositionOnGraphSystem>());
      Add(systems.Create<UpdateTransformPositionSystem>());
      Add(systems.Create<UpdateTransformRotationSystem>());
      Add(systems.Create<RemoveGraphSegmentsOnCloseSystem>());
      Add(systems.Create<CreatePathCalculationForRoadMoverByRequestSystem>());


      //Add(systems.Create<RotateAlongDirectionSystem>());
      //Add(systems.Create<RemoveMovementPointOnCloseSystem>());
    }
  }
}