using UnityEngine;

namespace Core.Features.Creatures
{
    public interface ICreatureFacade
    {
        GameEntity CreateMob(Vector3 at);
    }
}