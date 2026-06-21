using Entitas;

namespace Core.DestinationPoint.Systems
{
    public class AddSelectedMoverIdToMoveDestinationPointRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _selectedMovers;


        public AddSelectedMoverIdToMoveDestinationPointRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.MoveDestinationPointRequest,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight));
            
            _selectedMovers = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.RoadMover,
                GameMatcher.Id,
                GameMatcher.Selected));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                foreach (var selectedMover in _selectedMovers)
                {
                    request.ReplaceRoadMoverId(selectedMover.Id);
                }
            }
        }
    }
}