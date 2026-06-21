using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.Crew.Behaviours
{
    public class CrewAvatarRegistrar : EntityComponentRegistrar
    {
        [SerializeField] public CrewAvatar m_CrewAvatar;

        public override void RegisterComponents()
        {
            Entity.AddCrewAvatar(m_CrewAvatar);
        }

        public override void UnregisterComponents()
        {
            if (Entity.hasCrewAvatar)
            {
                Entity.RemoveCrewAvatar();
            }
        }
    }
}