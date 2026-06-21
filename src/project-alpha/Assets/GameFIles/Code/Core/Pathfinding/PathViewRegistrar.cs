using Core.Pathfinding.Behaviours;
using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.Pathfinding
{
    public class PathViewRegistrar : EntityComponentRegistrar
    {
        [SerializeField] private PathView m_pathView;

        public override void RegisterComponents()
        {
            Entity.AddGraphPathView(m_pathView);
        }

        public override void UnregisterComponents()
        {
            if (Entity.hasGraphPathView)
            {
                Entity.RemoveGraphPathView();
            }
        }
    }
}