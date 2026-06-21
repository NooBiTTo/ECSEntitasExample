using System.Collections.Generic;
using Entitas;

namespace Core.Crew.Systems
{
    public class UpdateCrewVisualsPositionSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _roads;
        private readonly IGroup<GameEntity> _visuals;
        private readonly IGroup<GameEntity> _crews;
        private List<GameEntity> _buffer = new List<GameEntity>(8);

        public UpdateCrewVisualsPositionSystem(GameContext game)
        {
            _visuals = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CrewAvatarVisual,
                    GameMatcher.WorldPosition,
                    GameMatcher.CrewAvatarID
                ));
            
            _crews = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Crew,
                    GameMatcher.CrewAvatarID,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight,
                    GameMatcher.PositionUpdatedFlag));
            
            _roads = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RoadView));
        }

        public void Execute()
        {
            foreach (var visual in _visuals)
            foreach (var crew in _crews.GetEntities(_buffer))
            {
                if (crew.CrewAvatarID == visual.CrewAvatarID)
                {
                    foreach (var road in _roads)
                    {
                        if (road.RoadView.Id == crew.GraphEdgeID)
                        {
                            var splinePoint = road.RoadView.GetPointOnSpline(crew.GraphEdgeWeight);
                            visual.ReplaceWorldPosition(splinePoint.Position);
                            visual.ReplaceWorldRotation(splinePoint.Rotation);
                            crew.isPositionUpdatedFlag = false;
                        }
                    }
                }
            }
        }
    }
}