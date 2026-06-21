using System.Collections.Generic;
using UnityEngine;

namespace GameFiles.Code.Common.Windows.Configs
{
  [CreateAssetMenu(fileName = "windowsConfig", menuName = "AD/Window Config")]
  public class WindowsConfig : ScriptableObject
  {
    public List<WindowConfig> WindowConfigs;
  }
}