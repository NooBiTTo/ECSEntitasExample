using UnityEngine;

namespace Core.Features.Effects.Factories
{
    public interface IEffectFactory
    {
        Effect Create(EffectId effectId, Vector3 position);
    }
}