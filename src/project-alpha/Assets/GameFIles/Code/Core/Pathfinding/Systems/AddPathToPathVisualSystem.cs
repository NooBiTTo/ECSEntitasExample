using Entitas;

namespace Core.Pathfinding.Systems
{
    public class AddPathToPathVisualSystem : IExecuteSystem
    {
        private IGroup<GameEntity> _pathes;
        private readonly IGroup<GameEntity> _visuals;

        public AddPathToPathVisualSystem(GameContext game)
        {
            _pathes = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphPath,
                GameMatcher.GraphPathSegments,
                GameMatcher.RoadMoverId
            ));

            _visuals = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphPathVisual,
                GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var path in _pathes)
            {
                foreach (var visual in _visuals)
                {
                    if (visual.RoadMoverId == path.RoadMoverId)
                    {
                        visual.ReplaceGraphPathSegments(path.GraphPathSegments);
                        visual.isPositionUpdatedFlag = true;
                        visual.isActive = true;
                    }
                }
            }
        }
    }
}