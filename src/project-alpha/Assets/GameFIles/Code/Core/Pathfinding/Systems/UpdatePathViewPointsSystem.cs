using System.Collections.Generic;
using Entitas;

namespace Core.Pathfinding.Systems
{
    public class UpdatePathViewPointsSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _views;
        private List<GameEntity> _buffer = new List<GameEntity>(8);

        public UpdatePathViewPointsSystem(GameContext game)
        {
            _views = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphPathView,
                GameMatcher.GraphPathSegments));
        }

        public void Execute()
        {
            foreach (var _view in _views.GetEntities(_buffer))
            {
                _view.GraphPathView.UpdatePath(_view.GraphPathSegments);
            }
        }
    }
}