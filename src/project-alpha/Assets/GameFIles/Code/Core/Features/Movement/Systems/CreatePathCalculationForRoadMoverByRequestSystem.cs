using Entitas;
using GameFiles.Code.Common.Entity;

namespace Core.Features.Movement.Systems
{
    public class CreatePathCalculationForRoadMoverByRequestSystem : IExecuteSystem
    {
        private IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _movers;

        public CreatePathCalculationForRoadMoverByRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.MoveRoadMoverRequest,
                GameMatcher.PathEndEdgeID,
                GameMatcher.PathEndWeight,
                GameMatcher.RoadMoverId));
            
            _movers = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.RoadMover,
                GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                foreach (var mover in _movers)
                {
                    if (mover.RoadMoverId == request.RoadMoverId)
                    {
                        var calculatePathRequest = CreateGameEntity.CalculatePathRequest(mover.GraphEdgeID,
                            mover.GraphEdgeWeight,
                            request.PathEndEdgeID,
                            request.PathEndWeight);

                        calculatePathRequest.ReplaceRoadMoverId(mover.RoadMoverId);
                    }
                }
            }
        }
    }
}