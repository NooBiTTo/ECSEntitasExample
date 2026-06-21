using Entitas;

namespace Core.Features.Animators.Systems
{
    public class UpdateAnimatorSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _animators;

        public UpdateAnimatorSystem(GameContext game)
        {
            _animators = game.GetGroup(GameMatcher
                .AllOf(GameMatcher.Animator));
        }

        public void Execute()
        {
            foreach (var animator in _animators)
            {
                //todo
                // var state = animator.Animator.GetCurrentState();
                // animator.AnimatorBehaviour.SetState(state);
            }
        }
    }
}