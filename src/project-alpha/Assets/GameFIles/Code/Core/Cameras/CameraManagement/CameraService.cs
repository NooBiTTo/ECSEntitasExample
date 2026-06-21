using UnityEngine;

namespace Core.Cameras.CameraManagement
{
    public class CameraService : ICameraService
    {
        private Camera _camera;

        public Camera MainCamera => _camera;

        public void Initialize(Camera camera)
        {
            _camera = camera;
        }
    }
}