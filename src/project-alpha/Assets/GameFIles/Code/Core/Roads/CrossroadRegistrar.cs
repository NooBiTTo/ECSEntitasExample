using Core.Roads.Behaviours;
using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.Roads
{
    public class CrossroadRegistrar : EntityComponentRegistrar
    {
        [SerializeField] public Crossroad m_Crossroad;

        public override void RegisterComponents()
        {
            Entity.AddCrossroadView(m_Crossroad);
        }

        public override void UnregisterComponents()
        {
            if (Entity.hasCrossroadView)
            {
                Entity.RemoveCrossroadView();
            }
        }
    }
}