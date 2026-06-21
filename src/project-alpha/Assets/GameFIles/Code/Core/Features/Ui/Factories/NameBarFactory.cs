using GameFiles.Code.Common.Entity;
using GameFiles.Code.Infrastructure.Identifiers;
using UnityEngine;

namespace Core.Features.Ui.Factories
{
    public class NameBarFactory : INameBarFactory
    {

        public GameEntity Create(Vector3 at, int targetId)
        {
            return CreateEntity.Empty()
                    .AddId(ID.Next())
                    .AddWorldPosition(at)
                    .AddRotationValue(new Quaternion())
                    .AddViewPath("UI/Core/Creatures/nameBar")
                    .AddEntityLink(targetId)
                
                    .AddFollowPosition(Vector3.zero)
                    .AddFollowPositionOffset(new Vector3(0, 2, 0))
                    .AddTargetId(targetId)
                ;
        }
    }
}