using Core.Crew.Systems;
using Core.Features.Animators.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Crew
{
  public class CrewFeature : Feature
  {
    public CrewFeature(ISystemFactory systems)
    {
      Add(systems.Create<CreateCrewAvatarByRequestSystem>());
      Add(systems.Create<AttachAvatarIdToCrewByRequestSystem>());
      Add(systems.Create<UpdateCrewVisualsPositionSystem>());
      Add(systems.Create<SyncSelectedCrewVisualAndCrewSystem>());
      Add(systems.Create<SetSelectionCrewViewSystem>());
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