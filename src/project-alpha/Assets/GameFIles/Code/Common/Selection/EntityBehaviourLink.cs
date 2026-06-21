using GameFiles.Code.Infrastructure.View;
using UnityEngine;

namespace GameFiles.Code.Common.Selection
{
    public class EntityBehaviourLink : MonoBehaviour
    {
        [SerializeField] private EntityBehaviour m_entityBehaviour;
        public EntityBehaviour EntityBehaviour => m_entityBehaviour;
    }
}