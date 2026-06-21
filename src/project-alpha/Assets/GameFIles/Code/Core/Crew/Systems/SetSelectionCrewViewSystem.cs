using Entitas;

namespace Core.Crew.Systems
{
    public class SetSelectionCrewViewSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _avatars;

        public SetSelectionCrewViewSystem(GameContext game)
        {
            _avatars = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CrewAvatar
                ));
        }

        public void Execute()
        {
            foreach (var avatar in _avatars)
            {
                if (avatar.isSelected != avatar.CrewAvatar.IsSelected.Value)
                {
                    avatar.CrewAvatar.IsSelected.Value = avatar.isSelected;
                }
            }
        }
    }
}