using R3;

namespace Core.Storage.Service
{
    public class GameStorageService : IGameStorageService
    {
        public ReactiveProperty<float> GameTime { get; set; } = new ReactiveProperty<float>();
    }
}