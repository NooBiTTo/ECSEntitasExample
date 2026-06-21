using System.Collections.Generic;
using Core.Roads.Behaviours;
using Entitas;

namespace Core.DestinationPoint.Systems
{
    public class UpdateDestinationPointViewPositionSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _points;
        private readonly IGroup<GameEntity> _roads;
        private List<GameEntity> _buffer = new List<GameEntity>(8);

        public UpdateDestinationPointViewPositionSystem(GameContext game)
        {
            _points = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.DestinationPoint,
                GameMatcher.GraphEdgeID,
                GameMatcher.GraphEdgeWeight,
                GameMatcher.PositionUpdatedFlag));
            
            _roads = game.GetGroup(GameMatcher.AllOf(GameMatcher.RoadView));
        }

        public void Execute()
        {
            foreach (var point in _points.GetEntities(_buffer))
            {
                foreach (var road in _roads)
                {
                    if (road.RoadView.Id == point.GraphEdgeID && point.isPositionUpdatedFlag)
                    {
                        RoadPointData pointOnSpline = road.RoadView.GetPointOnSpline(point.GraphEdgeWeight);
                        point.ReplaceWorldPosition(pointOnSpline.Position);
                        point.ReplaceWorldRotation(pointOnSpline.Rotation);
                        point.isActive = true;
                        point.isPositionUpdatedFlag = false;
                    }
                }
            }
        }
    }
}