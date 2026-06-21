using Core.Crew.Factories;
using Entitas;

namespace Core.DestinationPoint.Systems
{
    public class CreateDestinationPointByRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;

        private readonly ICrewVisualsFactory _crewVisualsFactory;

        public CreateDestinationPointByRequestSystem(GameContext game, ICrewVisualsFactory crewVisualsFactory)
        {
            _crewVisualsFactory = crewVisualsFactory;
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CreateDestinationPointViewRequest,
                    GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                _crewVisualsFactory.CreateDestinationPointVisual(request.RoadMoverId);
            }
        }
    }
}