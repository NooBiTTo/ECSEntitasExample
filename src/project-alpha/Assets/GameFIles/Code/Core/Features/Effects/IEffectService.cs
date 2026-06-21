using UnityEngine;

namespace Core.Features.Effects
{
    public interface IEffectService
    {
        void Instantiate(EffectId effectId, Vector3 position);
    }
}