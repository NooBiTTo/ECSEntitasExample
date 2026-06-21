using UnityEngine;

namespace Core.Input.Services
{
  public interface IInputService
  {
    float GetVerticalAxis();
    float GetHorizontalAxis();
    bool HasAxisInput();
    
    bool GetLeftMouseButtonDown();
    bool GetRightMouseButtonDown();
    Vector2 GetScreenMousePosition();
    Vector3 GetWorldMousePosition();
    RaycastHit RayCastFromCamera();
    RaycastHit RayCastFromCamera(LayerMask layerMask);
    bool GetLeftMouseButtonUp();
  }
}