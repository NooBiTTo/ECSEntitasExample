using Entitas;
using GameFiles.Code.Common.Extensions;

namespace Core.Features.Animators.Systems
{
    public class SelectObjectSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _selectables;

        public SelectObjectSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher
                    .AllOf(
                        GameMatcher.SelectRequest,
                        GameMatcher.SelectableObjectId))
                ;

            _selectables = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.SelectableObject,
                    GameMatcher.Id));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                foreach (var selectable in _selectables)
                {
                    if (selectable.Id == request.SelectableObjectId)
                    {
                        selectable.isSelected = true;
                        break;
                    }
                }
            }
        }
    }
}