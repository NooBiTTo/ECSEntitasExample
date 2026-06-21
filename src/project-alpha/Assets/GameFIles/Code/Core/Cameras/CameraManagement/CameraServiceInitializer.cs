using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.Cameras.CameraManagement
{
    public class CameraServiceInitializer : MonoBehaviour, IInitializable
    {
        public Camera Camera;
        
        private ICameraService _cameraService;

        [Inject]
        private void Construct(ICameraService cameraService)
        {
            _cameraService = cameraService;
        }

        public void Initialize()
        {
            _cameraService.Initialize(Camera);
        }
    }
}