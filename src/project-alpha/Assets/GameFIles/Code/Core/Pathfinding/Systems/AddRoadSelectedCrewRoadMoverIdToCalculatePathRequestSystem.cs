using Entitas;

namespace Core.Pathfinding.Systems
{
    public class AddRoadSelectedCrewRoadMoverIdToCalculatePathRequestSystem : IExecuteSystem
    {
        private IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _selectedCrews;

        public AddRoadSelectedCrewRoadMoverIdToCalculatePathRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.CalculatePathRequest,
                GameMatcher.PathStartEdgeID,
                GameMatcher.PathStartWeight,
                GameMatcher.PathEndEdgeID,
                GameMatcher.PathEndWeight
            ));
            
            _selectedCrews = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.Crew,
                GameMatcher.Selected,
                GameMatcher.RoadMoverId,
                GameMatcher.RoadMover));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                foreach (var selectedCrew in _selectedCrews)
                {
                    request.ReplaceRoadMoverId(selectedCrew.RoadMoverId);
                }
            }
        }
    }
}