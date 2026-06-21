using Core.Crew.Factories;
using Entitas;

namespace Core.Pathfinding.Systems
{
    public class CreatePathVisualByRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;

        private readonly ICrewVisualsFactory _crewVisualsFactory;

        public CreatePathVisualByRequestSystem(GameContext game, ICrewVisualsFactory crewVisualsFactory)
        {
            _crewVisualsFactory = crewVisualsFactory;
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CreateGraphPathViewRequest,
                    GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                _crewVisualsFactory.CreatePathVisual(request.RoadMoverId);
            }
        }
    }
}