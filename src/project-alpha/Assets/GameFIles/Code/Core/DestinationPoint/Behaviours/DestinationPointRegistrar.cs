using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.DestinationPoint.Behaviours
{
    public class DestinationPointRegistrar : EntityComponentRegistrar
    {
        [SerializeField] public DestinationPointView m_DestinationPointView;
        
        public override void RegisterComponents()
        {
            Entity.AddDestinationPointView(m_DestinationPointView);
        }
        
        public override void UnregisterComponents()
        {
            if (Entity.hasDestinationPointView)
            {
                Entity.RemoveDestinationPointView();
            }
        }
    }
}