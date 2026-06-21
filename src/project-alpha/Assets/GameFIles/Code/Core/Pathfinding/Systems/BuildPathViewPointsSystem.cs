using System.Collections.Generic;
using Entitas;

namespace Core.Pathfinding.Systems
{
    public class BuildPathViewPointsSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _views;
        private List<GameEntity> _buffer = new List<GameEntity>(8);

        public BuildPathViewPointsSystem(GameContext game)
        {
            _views = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphPathView,
                GameMatcher.GraphPathSegments));
        }

        public void Execute()
        {
            foreach (var _view in _views.GetEntities(_buffer))
            {
                if (_view.isPositionUpdatedFlag)
                {
                    _view.GraphPathView.BuildPath(_view.GraphPathSegments);
                    _view.isPositionUpdatedFlag = false;
                }
            }
        }
    }
}