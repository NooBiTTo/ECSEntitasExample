using Core.Pathfinding.Pathfinding;
using Entitas;
using UnityEngine;

namespace Core.Features.Movement.Systems
{
    public class UpdateRoadMoverPositionOnGraphSystem : IExecuteSystem
    {
        private readonly GameContext _game;
        private readonly IGroup<GameEntity> _movers;
        private readonly IGroup<GameEntity> _edges;

        public UpdateRoadMoverPositionOnGraphSystem(GameContext game)
        {
            _game = game;
            _movers = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RoadMover,
                    GameMatcher.GraphPathSegments,
                    GameMatcher.Speed));

            _edges = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.GraphEdge,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight));
        }

        public void Execute()
        {
            foreach (GameEntity mover in _movers)
            {
                var distance = mover.Speed * _game.IngameDeltaTime;
                
                CalculateDistance(distance, mover.GraphPathSegments[0], mover);
                foreach (GameEntity edge in _edges)
                {
                    if (edge.GraphEdgeID == mover.GraphPathSegments[0].EdgeId)
                    {
                        mover.ReplaceGraphEdgeID(edge.GraphEdgeID);
                        mover.ReplaceGraphEdgeWeight(mover.GraphPathSegments[0].StartWeight);
                        mover.isPositionUpdatedFlag = true;
                    }
                }
            }
        }

        private bool CalculateDistance(float distance, PathSegment currentSegment, GameEntity mover)
        {
            if (distance < currentSegment.Distance)
            {
                currentSegment.StartWeight += distance;
                currentSegment.Distance = currentSegment.EndWeight - currentSegment.StartWeight;
                return true;
            }
            else
            {
                if (mover.GraphPathSegments.Count <= 1)
                {
                    currentSegment.StartWeight = currentSegment.EndWeight;
                    return true;
                }
                else
                {
                    mover.GraphPathSegments.RemoveAt(0);
                    return CalculateDistance(distance, mover.GraphPathSegments[0], mover);
                }
            }
        }
    }
}