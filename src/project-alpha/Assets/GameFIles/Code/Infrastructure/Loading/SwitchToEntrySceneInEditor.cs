using GameFiles.Code.Infrastructure.LifetimeScopes;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Loading
{
  // Has execution order to start before every other script
  public class SwitchToEntrySceneInEditor : MonoBehaviour
  {
#if UNITY_EDITOR
    private const int EntrySceneIndex = 0;
    
    public bool _enabled = true;

    [ RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private void Awake()
    {
      if (FindAnyObjectByType<ProjectLifetimeScope>() != null || _enabled == false) 
        return;
      
      foreach (GameObject root in gameObject.scene.GetRootGameObjects()) 
        root.SetActive(false);

      SceneManager.LoadScene(EntrySceneIndex);
    }
#endif
  }
}