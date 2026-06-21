using Entitas;

namespace Core.Pathfinding.Systems
{
    public class AddPathToRoadMoverSystem : IExecuteSystem
    {
        private IGroup<GameEntity> _pathes;
        private readonly IGroup<GameEntity> _movers;

        public AddPathToRoadMoverSystem(GameContext game)
        {
            _pathes = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphPath,
                GameMatcher.GraphPathSegments,
                GameMatcher.RoadMoverId
            ));

            _movers = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.RoadMover,
                GameMatcher.RoadMoverId));
        }

        public void Execute()
        {
            foreach (var path in _pathes)
            {
                path.isDestructed = true;
                foreach (var mover in _movers)
                {
                    if (mover.RoadMoverId == path.RoadMoverId)
                    {
                        mover.ReplaceGraphPathSegments(path.GraphPathSegments);
                    }
                }
            }
        }
    }
}