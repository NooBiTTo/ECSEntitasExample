using UnityEngine;

namespace Core.Features.Ui.Factories
{
    public interface INameBarFactory
    {
        GameEntity Create(Vector3 at, int targetId);
    }
}