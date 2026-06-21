using UnityEngine;

namespace GameFiles.Code.Common.Windows
{
  public interface IWindowFactory
  {
    public void SetUIRoot(RectTransform uiRoot);
    public BaseWindow CreateWindow(WindowId windowId);
  }
}