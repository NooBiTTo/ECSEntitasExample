using Entitas;

namespace Core.Features.Animators.Systems
{
    public class ApplyMoveAnimatorSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _animators;

        public ApplyMoveAnimatorSystem(GameContext game)
        {
            _animators = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Animator,
                    GameMatcher.Direction,
                    GameMatcher.Speed,
                    GameMatcher.MovementAvailable,
                    GameMatcher.Moving));
        }

        public void Execute()
        {
            foreach (var animator in _animators)
            {
                // animator.AnimatorController.UpdateLocomotion(animator.Direction);
            }
        }
    }
}