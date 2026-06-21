#if CONSOLE
using System;
using Code.Core.Input.Services;
using Loggers;
using UnityEngine;
using LogType = Loggers.LogType;

namespace Code.Core.Input.Service
{
  public class ConsoleInputService : IInputService
  {
    private Camera _mainCamera;
    private Vector3 _screenPosition;

    public Camera CameraMain
    {
      get
      {
        if(_mainCamera == null && Camera.main != null)
          _mainCamera = Camera.main;
        
        return _mainCamera;
      }
    }

    public Vector2 GetScreenMousePosition() => Vector2.zero;

    public Vector3 GetWorldMousePosition()
    {
      return Vector2.zero;
    }

    public RaycastHit RayCastFromCamera()
    {
      return new RaycastHit();
    }

    public bool HasAxisInput() => GetHorizontalAxis() != 0 || GetVerticalAxis() != 0;
    
    public float GetVerticalAxis() => 0;
    public float GetHorizontalAxis() => 0;


    public bool GetLeftMouseButton() => false;

    public bool GetLeftMouseButtonDown() => false;
    
    public bool GetLeftMouseButtonUp() => false;
  }
}
#endif