using Entitas;

namespace Core.Crew.Systems
{
    public class SyncSelectedCrewVisualAndCrewSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _visuals;
        private readonly IGroup<GameEntity> _crews;

        public SyncSelectedCrewVisualAndCrewSystem(GameContext game)
        {
            _visuals = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CrewAvatarVisual,
                    GameMatcher.CrewAvatarID,
                    GameMatcher.CrewGUID
                ));

            _crews = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Crew,
                    GameMatcher.CrewAvatarID,
                    GameMatcher.Guid));
        }

        public void Execute()
        {
            foreach (var visual in _visuals)
            foreach (var crew in _crews)
            {
                if(crew.Guid != visual.CrewGUID)
                    continue;
                
                if (visual.isSelected && crew.isSelected == false)
                {
                    crew.isSelected = true;
                }

                if (crew.isSelected && visual.isSelected == false)
                {
                    crew.isSelected = true;
                }
            }
        }
    }
}