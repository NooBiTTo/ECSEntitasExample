using Entitas;

namespace Core.Features.IngameTime.Systems
{
    public class ChangeIngameTimeScaleByRequestSystem : IExecuteSystem
    {
        private GameContext _game;
        private IGroup<GameEntity> _requests;

        public ChangeIngameTimeScaleByRequestSystem(GameContext game)
        {
            _game = game;
            _requests = game.GetGroup(GameMatcher.AllOf(GameMatcher.ChangeIngameTimeScale,
                GameMatcher.ChangeRequest));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                if (_game.ingameTimeScale.Value != request.ChangeIngameTimeScale)
                {
                    _game.ReplaceIngameTimeScale(request.ChangeIngameTimeScale);
                }
            }
        }
    }
}