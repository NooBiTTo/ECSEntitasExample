using System.Collections.Generic;
using UnityEngine;

namespace Core.Features.Effects.Configs
{
    [CreateAssetMenu(fileName = "effectsConfig", menuName = "Configs/Effects", order = 0)]
    public class EffectsConfig : ScriptableObject
    {
        public List<EffectConfig> EffectConfigs;
    }
}