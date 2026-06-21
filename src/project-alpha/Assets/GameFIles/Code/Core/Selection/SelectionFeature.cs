using Core.Features.Animators.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Crew
{
  public class SelectionFeature : Feature
  {
    public SelectionFeature(ISystemFactory systems)
    {
       Add(systems.Create<EmitRequestToSelectObjectOnClickSystem>());
       
       Add(systems.Create<DeselectSystem>());
       Add(systems.Create<SelectObjectSystem>());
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