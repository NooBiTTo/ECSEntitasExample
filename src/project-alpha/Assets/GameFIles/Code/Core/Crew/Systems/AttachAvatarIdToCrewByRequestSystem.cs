using Entitas;

namespace Core.Crew.Systems
{
    public class AttachAvatarIdToCrewByRequestSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _crews;
        private readonly IGroup<GameEntity> _avatars;

        public AttachAvatarIdToCrewByRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.AttachAvatarToCrewRequest,
                    GameMatcher.CrewGUID,
                    GameMatcher.CrewAvatarID));

            _crews = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Crew,
                    GameMatcher.Guid));

            _avatars = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CrewAvatarVisual,
                    GameMatcher.CrewAvatarID));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;

                foreach (var avatar in _avatars)
                {
                    if (avatar.CrewAvatarID == request.CrewAvatarID)
                    {
                        foreach (var crew in _crews)
                        {
                            if (crew.Guid == request.CrewGUID)
                            {
                                crew.ReplaceCrewAvatarID(avatar.CrewAvatarID);
                            }
                        }
                    }
                }
            }
        }
    }
}