using R3;
using UnityEngine;

namespace Core.Crew.Behaviours
{
    public class CrewAvatar : MonoBehaviour
    {
        [SerializeField] private GameObject m_selectionFlag;
        public ReactiveProperty<bool> IsSelected = new ReactiveProperty<bool>();

        private void Awake()
        {
            m_selectionFlag.SetActive(false);
            
            IsSelected
                .Subscribe( x => m_selectionFlag.SetActive(x))
                .AddTo(this);
        }
    }
}