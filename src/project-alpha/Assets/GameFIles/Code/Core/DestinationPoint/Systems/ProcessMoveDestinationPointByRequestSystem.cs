using Entitas;
using GameFiles.Code.Common.Entity;

namespace Core.DestinationPoint.Systems
{
    public class ProcessMoveDestinationPointByRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _points;


        public ProcessMoveDestinationPointByRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.MoveDestinationPointRequest,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight,
                    GameMatcher.RoadMoverId));
            
            _points = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.DestinationPoint,
                GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                foreach (var point in _points)
                {
                    if (point.RoadMoverId == request.RoadMoverId)
                    {
                        point.ReplaceGraphEdgeID(request.GraphEdgeID);
                        point.ReplaceGraphEdgeWeight(request.GraphEdgeWeight);
                        point.isPositionUpdatedFlag = true;
                        CreateGameEntity.StartMoveRoadMoverRequest(point.RoadMoverId, point.GraphEdgeID, point.GraphEdgeWeight);
                    }
                }
            }
        }
    }
}
    