using Entitas;
using UnityEngine;

namespace Core.Features.Rotations.Systems
{
    public class RotateTowardsDirectionSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _rotators;

        public RotateTowardsDirectionSystem(GameContext game)
        {
            _rotators = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Direction,
                    GameMatcher.RotationValue,
                    GameMatcher.RotatingAvailable
                ));
        }

        public void Execute()
        {
            foreach (var rotator in _rotators)
            {
                var direction = rotator.Direction;
                
                float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
                
                rotator.ReplaceRotationValue(Quaternion.Euler(0f, angle, 0f));
            }
        }
    }
}