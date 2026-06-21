using Entitas;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;

namespace Core.Features.GameSpeed.Systems
{
    public class ChangeGameSpeedByRequestSystem : IExecuteSystem
    {
        private GameContext _game;
        private IGroup<GameEntity> _requests;

        public ChangeGameSpeedByRequestSystem(GameContext game)
        {
            _game = game;
            _requests = game.GetGroup(GameMatcher.AllOf(GameMatcher.ChangeGameSpeed,
                GameMatcher.ChangeRequest));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                if (_game.GameSpeed != request.ChangeGameSpeed)
                {
                    _game.ReplaceGameSpeed(request.ChangeGameSpeed);
                    CreateGameEntity.ChangeIngameTimeScaleRequest(_game.GameSpeed.ConvertToTimeScale());
                }
            }
        }
    }
}