using Entitas;

namespace Core.Features.IngameTime.Systems
{
    public class UpdateIngameTimeSystem : IExecuteSystem
    {
        private readonly GameContext _game;
        
        public UpdateIngameTimeSystem(GameContext game)
        {
            _game = game;
        }

        public void Execute()
        {
            _game.ReplaceIngameTime(_game.ingameTime.Value + _game.ingameDeltaTime.Value);
        }
    }
}