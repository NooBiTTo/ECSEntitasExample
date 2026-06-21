using Core.Common.Time;
using Entitas;

namespace Core.Features.IngameTime.Systems
{
    public class UpdateIngameDeltaTimeSystem : IExecuteSystem
    {
        private readonly GameContext _game;
        private readonly ITimeService _timeService;

        public UpdateIngameDeltaTimeSystem(GameContext game, ITimeService timeService)
        {
            _game = game;
            _timeService = timeService;
        }

        public void Execute()
        {
            _game.ReplaceIngameDeltaTime(_timeService.DeltaTime * _game.ingameTimeScale.Value);
        }
    }
}