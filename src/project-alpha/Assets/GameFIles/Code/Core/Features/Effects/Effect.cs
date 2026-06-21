using UnityEngine;

namespace Core.Features.Effects
{
    public class Effect : MonoBehaviour      
    {
        
        private void Start()
        {
            //todo remove
            Destroy(gameObject, 2f);
        }
    }
}