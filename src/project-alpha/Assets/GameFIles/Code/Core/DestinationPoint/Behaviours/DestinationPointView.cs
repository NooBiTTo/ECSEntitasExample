using R3;
using UnityEngine;

namespace Core.DestinationPoint.Behaviours
{
    public class DestinationPointView : MonoBehaviour
    {
        public ReactiveProperty<bool> IsActive = new ReactiveProperty<bool>(false);

        private void Awake()
        {
            IsActive
                .Subscribe(SetActive)
                .AddTo(this);
        }

        private void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}