using GameFiles.Code.Common.StaticData;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Core.Features.Effects.Factories
{
    public class EffectFactory : IEffectFactory
    {
        private readonly IStaticDataService _staticData;
        private readonly IObjectResolver _container;

        public EffectFactory(IStaticDataService staticData, IObjectResolver container)
        {
            _container = container;
            _staticData = staticData;
        }

        public Effect Create(EffectId effectId, Vector3 position)
        {
            var prefab = PrefabFor(effectId);
            var instance = Object.Instantiate(prefab, position, Quaternion.identity);
            var effect = instance.GetComponent<Effect>();
            _container.Inject(effect);
            return effect;
        }
        
        private GameObject PrefabFor(EffectId id) =>
            _staticData.GetEffectPrefab(id);
    }
}