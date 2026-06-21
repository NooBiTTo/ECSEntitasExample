using Entitas;

namespace Core.Features.Movement.Systems
{
    public class UpdateFollowPositionSystem : IExecuteSystem
    {
        private static GameContext GameContext => Contexts.sharedInstance.game;
        
        private readonly IGroup<GameEntity> _followers;
        private readonly IGroup<GameEntity> _targets;

        public UpdateFollowPositionSystem(GameContext game)
        {
            _followers = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.FollowPosition,
                    GameMatcher.TargetId
                    ));

            _targets = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Id,
                    GameMatcher.WorldPosition
                    ));
        }

        public void Execute()
        {
            foreach (var follower in _followers)
            {
                var target = GameContext.GetEntityWithId(follower.TargetId);
                if(_targets.ContainsEntity(target) == false)
                    continue;

                if (follower.hasFollowPositionOffset)
                {
                    follower.ReplaceFollowPosition(target.WorldPosition+follower.FollowPositionOffset);
                }
                else
                {
                    follower.ReplaceFollowPosition(target.WorldPosition);
                }
            }
        }
    }
}