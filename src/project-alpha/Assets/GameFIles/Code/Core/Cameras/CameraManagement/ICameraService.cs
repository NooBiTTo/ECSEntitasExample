using UnityEngine;

namespace Core.Cameras.CameraManagement
{
    public interface ICameraService
    {
        Camera MainCamera { get; }
        
        void Initialize(Camera camera);
    }
}