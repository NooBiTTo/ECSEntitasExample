using System.Collections.Generic;
using Entitas;
using UnityEngine;

namespace Core.Features.Movement.Systems
{
    public class RemoveGraphSegmentsOnCloseSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _movers;
        private readonly List<GameEntity> _buffer = new (64);

        public RemoveGraphSegmentsOnCloseSystem(GameContext game)
        {
            _movers = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RoadMover,
                    GameMatcher.GraphPathSegments,
                    GameMatcher.GraphEdgeID,
                    GameMatcher.GraphEdgeWeight));
        }

        public void Execute()
        {
            foreach (GameEntity mover in _movers.GetEntities(_buffer))
            {
                if (mover.GraphPathSegments.Count <= 0)
                {
                    mover.RemoveGraphPathSegments();
                }
                else if (mover.GraphPathSegments.Count <= 1
                         && mover.GraphPathSegments[0].EdgeId == mover.GraphEdgeID
                         && Mathf.Approximately(mover.GraphPathSegments[0].EndWeight, mover.GraphEdgeWeight))
                {
                    mover.RemoveGraphPathSegments();
                }
            }
        }
    }
}