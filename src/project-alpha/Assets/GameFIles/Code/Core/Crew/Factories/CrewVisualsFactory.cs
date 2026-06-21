using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Common.StaticData;
using GameFiles.Code.Infrastructure.Identifiers;
using GameFiles.Code.Infrastructure.View;
using UnityEngine;

namespace Core.Crew.Factories
{
    public class CrewVisualsFactory : ICrewVisualsFactory
    {
        private readonly IStaticDataService _staticDataService;

        public CrewVisualsFactory(IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;   
        }
        
        public GameEntity CreateCrewVisual(string crewGUID, Vector3 position, Quaternion forwardDirection)
        {
            int id = ID.Next();
            return CreateEntity.Empty()
                .With(x => x.isCrewAvatarVisual = true)
                .With(x => x.isSelectableObject = true)
                .AddCrewGUID(crewGUID)
                .AddCrewAvatarID(id)
                .AddId(id)
                .AddViewPrefab(_staticDataService.GetCrewAvatarVisual().GetComponent<EntityBehaviour>())
                .AddWorldPosition(position)
                .AddWorldRotation(forwardDirection)
                ;
        }
        
        public GameEntity CreateDestinationPointVisual(int roadMoverId)
        {
            int id = ID.Next();
            return CreateEntity.Empty()
                    .With(x => x.isDestinationPoint = true)
                    .AddId(id)
                    .AddRoadMoverId(roadMoverId)
                    .AddViewPrefab(_staticDataService.GetDestinationPointPrefab().GetComponent<EntityBehaviour>())
                    .AddWorldPosition(Vector3.zero)
                    .AddWorldRotation(Quaternion.identity)
                ;
        }

        public GameEntity CreatePathVisual(int roadMoverId)
        {
            int id = ID.Next();
            return CreateEntity.Empty()
                    .With(x => x.isGraphPathVisual = true)
                    .AddId(id)
                    .AddRoadMoverId(roadMoverId)
                    .AddViewPrefab(_staticDataService.GetPathViewPrefab().GetComponent<EntityBehaviour>())
                ;
        }
    }
}