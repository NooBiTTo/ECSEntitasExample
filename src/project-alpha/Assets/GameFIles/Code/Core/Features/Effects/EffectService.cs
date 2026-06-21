using Core.Features.Effects.Factories;
using UnityEngine;

namespace Core.Features.Effects
{
    public class EffectService : IEffectService
    {
        private readonly IEffectFactory _effectFactory;

        public EffectService(IEffectFactory effectFactory)
        {
            _effectFactory = effectFactory;
        }
        
        public void Instantiate(EffectId effectId, Vector3 position)
        {
            _effectFactory.Create(effectId, position);
        }
    }
}