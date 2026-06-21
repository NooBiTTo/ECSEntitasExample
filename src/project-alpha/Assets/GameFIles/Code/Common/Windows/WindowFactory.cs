using GameFiles.Code.Common.StaticData;
using UnityEngine;
using VContainer;

namespace GameFiles.Code.Common.Windows
{
  public class WindowFactory : IWindowFactory
  {
    private readonly IStaticDataService _staticData;
    private readonly IObjectResolver _container;
    private RectTransform _uiRoot;

    public WindowFactory(IStaticDataService staticData, IObjectResolver container)
    {
      _staticData = staticData;
      _container = container;
    }

    public void SetUIRoot(RectTransform uiRoot) =>
      _uiRoot = uiRoot;

    public BaseWindow CreateWindow(WindowId windowId)
    {
      var prefab = PrefabFor(windowId);
      var instance = Object.Instantiate(prefab, _uiRoot);
      var window = instance.GetComponent<BaseWindow>();
      _container.Inject(window);
      return window;
    }

    private GameObject PrefabFor(WindowId id) =>
      _staticData.GetWindowPrefab(id);
  }
}