using Entitas;
using UnityEngine;

namespace Core.Features.Rotations.Systems
{
    public class ApplyRotateToTransformSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _rotators;

        public ApplyRotateToTransformSystem(GameContext game)
        {
            _rotators = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RotationValue,
                    GameMatcher.Transform
                ));
        }

        public void Execute()
        {
            foreach (var rotator in _rotators)
            {
                rotator.Transform.rotation = 
                    Quaternion.Lerp(rotator.Transform.rotation, rotator.RotationValue, 0.1f);
            }
        }
    }
}