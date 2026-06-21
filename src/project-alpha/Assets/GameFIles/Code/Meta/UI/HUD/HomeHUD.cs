using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Common.Scenes;
using GameFiles.Code.Infrastructure.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace GameFiles.Code.Meta.UI.HUD
{
  public class HomeHUD : MonoBehaviour
  {
    public Button StartButton;

    private void Awake()
    {
      StartButton.onClick.AddListener(EnterGameLoadingState);
    }

    private void EnterGameLoadingState()
    {
      CreateMetaEntity.Empty()
        .AddStateType(StateType.Core)
        .AddSceneName(Scenes.Core)
        .With(x => x.isSceneChangeRequest = true)
        ;
    }
  }
}