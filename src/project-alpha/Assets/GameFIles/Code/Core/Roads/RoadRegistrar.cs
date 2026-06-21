using Core.Roads.Behaviours;
using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.Roads
{
    public class RoadRegistrar : EntityComponentRegistrar
    {
        [SerializeField] public Road m_Road;

        public override void RegisterComponents()
        {
            Entity.AddRoadView(m_Road);
        }

        public override void UnregisterComponents()
        {
            if (Entity.hasRoadView)
            {
                Entity.RemoveRoadView();
            }
        }
    }
}