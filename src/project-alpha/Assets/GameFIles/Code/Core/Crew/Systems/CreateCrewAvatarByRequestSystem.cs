using Core.Crew.Factories;
using Entitas;
using GameFiles.Code.Common.Entity;

namespace Core.Crew.Systems
{
    public class CreateCrewAvatarByRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;

        private readonly IGroup<GameEntity> _roads;
        private readonly ICrewVisualsFactory _crewVisualsFactory;

        public CreateCrewAvatarByRequestSystem(GameContext game, ICrewVisualsFactory crewVisualsFactory)
        {
            _crewVisualsFactory = crewVisualsFactory;
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CreateAvatarVisualRequest,
                    GameMatcher.CrewGUID,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight));

            _roads = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RoadView));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;

                foreach (var road in _roads)
                {
                    if (road.RoadView.Id == request.GraphEdgeID)
                    {
                        var splinePoint = road.RoadView.GetPointOnSpline(request.GraphEdgeWeight);
                        var crewVisual = _crewVisualsFactory.CreateCrewVisual(request.CrewGUID, splinePoint.Position, splinePoint.Rotation);
                        CreateGameEntity.AttachAvatarToCrewRequest(request.CrewGUID, crewVisual.CrewAvatarID);
                    }
                }
            }
        }
    }
}
