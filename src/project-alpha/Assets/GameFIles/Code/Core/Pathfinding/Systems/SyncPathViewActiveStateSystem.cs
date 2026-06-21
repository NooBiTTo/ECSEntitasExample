using Core.Roads.Behaviours;
using Entitas;

namespace Core.Pathfinding.Systems
{
    public class SyncPathViewActiveStateSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _views;

        public SyncPathViewActiveStateSystem(GameContext game)
        {
            _views = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.GraphPathView));
        }

        public void Execute()
        {
            foreach (var view in _views)
            {
                if (view.isActive != view.GraphPathView.IsActive.Value)
                {
                    view.GraphPathView.IsActive.Value = view.isActive;
                }
            }
        }
    }
}