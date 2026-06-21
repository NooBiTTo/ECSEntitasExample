using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

namespace Core.Input.Services
{
  public class StandaloneInputService : IInputService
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

    public Vector2 GetScreenMousePosition() => 
      CameraMain ? (Vector2) UnityEngine.Input.mousePosition : new Vector2();

    public Vector3 GetWorldMousePosition()
    {
      if(CameraMain == null)
        return Vector2.zero;
      
      _screenPosition.x = UnityEngine.Input.mousePosition.x;
      _screenPosition.y = UnityEngine.Input.mousePosition.y;
      _screenPosition.z = CameraMain.nearClipPlane;
      return CameraMain.ScreenToWorldPoint(_screenPosition);
    }
    
    public RaycastHit RayCastFromCamera(LayerMask layerMask)
    {
      Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
      RaycastHit hitData;

      if(Physics.Raycast(ray, out hitData, 1000, layerMask))
      {
        return hitData;
      }

      $"Ray cast not hitted"
        .Setup()
        .AddFeatureType(FeatureType.Core)
        .AddLogType(LogType.Error)
        .Log();
      
      return hitData;
    }

    public RaycastHit RayCastFromCamera()
    {
      return RayCastFromCamera(-5);
    }

    public bool HasAxisInput() => GetHorizontalAxis() != 0 || GetVerticalAxis() != 0;

    public float GetVerticalAxis() => UnityEngine.Input.GetAxis("Vertical");

    public float GetHorizontalAxis() => UnityEngine.Input.GetAxis("Horizontal");


    public bool GetLeftMouseButton() => 
      UnityEngine.Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject();

    public bool GetRightMouseButtonDown()
    {
      return UnityEngine.Input.GetMouseButtonDown(1) && !EventSystem.current.IsPointerOverGameObject();
    }

    public bool GetLeftMouseButtonDown() =>
      UnityEngine.Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject();
    
    public bool GetLeftMouseButtonUp() => 
      UnityEngine.Input.GetMouseButtonUp(0) && !EventSystem.current.IsPointerOverGameObject();
  }
}