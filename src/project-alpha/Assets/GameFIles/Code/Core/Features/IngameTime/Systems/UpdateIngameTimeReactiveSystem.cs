using Core.Storage.Service;
using Entitas;

namespace Core.Features.IngameTime.Systems
{
    public class UpdateIngameTimeReactiveSystem : IExecuteSystem
    {
        private readonly GameContext _game;
        private readonly IGameStorageService _storageService;

        public UpdateIngameTimeReactiveSystem(GameContext game, IGameStorageService storageService)
        {
            _game = game;
            _storageService = storageService;
        }

        public void Execute()
        {
            _storageService.GameTime.Value = _game.ingameTime.Value;
        }
    }
}