using Entitas;

namespace Core.Features.Movement.Systems
{
    public class ReplacePositionToFollowedSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _followers;

        public ReplacePositionToFollowedSystem(GameContext game)
        {
            _followers = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.FollowPosition,
                    GameMatcher.WorldPosition
                ));
        }

        public void Execute()
        {
            foreach (var follower in _followers)
            {
                follower.ReplaceWorldPosition(follower.FollowPosition);
            }
        }
    }
}