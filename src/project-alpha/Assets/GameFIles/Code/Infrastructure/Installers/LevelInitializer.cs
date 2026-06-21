using Core.Levels;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Installers
{
  public class LevelInitializer : MonoBehaviour, IInitializable
  {
    public Transform StartPoint;
    
    private ILevelDataProvider _levelDataProvider;

    [Inject]
    private void Construct(
      ILevelDataProvider levelDataProvider
      )
    {
      _levelDataProvider = levelDataProvider;
    }
    
    public void Initialize()
    {
      _levelDataProvider.SetStartPoint(StartPoint.position);
    }
  }
}