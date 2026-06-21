using R3;

namespace Core.Storage.Service
{
    public interface IGameStorageService
    {
        ReactiveProperty<float> GameTime { get; set; }
    }
}