using Entitas;
using UnityEngine;

namespace Core.Features.Movement.Systems
{
    public class UpdatePositionByDifferenceWithTransformSystem : IExecuteSystem
    {
        private const float MAX_SYNC_DISTANCE = 1f;
        
        private readonly IGroup<GameEntity> _movers;

        public UpdatePositionByDifferenceWithTransformSystem(GameContext game)
        {
            _movers = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.WorldPosition,
                    GameMatcher.Transform,
                    GameMatcher.SyncWorldPositionWithTransform));
        }
    
        public void Execute()
        {
            foreach (GameEntity mover in _movers)
            {
                if(Vector3.Distance(mover.Transform.position, mover.WorldPosition) > MAX_SYNC_DISTANCE)
                    continue;

                mover.ReplaceWorldPosition(mover.Transform.position);
            }
        }
    }
}