using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class LoadingMainMenuState : SimpleState
  {
    private readonly IGameStateMachine _stateMachine;
    private readonly ISceneLoader _sceneLoader;
    private readonly ILoadingViewService _loadingViewService;

    public LoadingMainMenuState(
      IGameStateMachine stateMachine, 
      ISceneLoader sceneLoader,
      ILoadingViewService loadingViewService
      )
    {
      _loadingViewService = loadingViewService;
      _stateMachine = stateMachine;
      _sceneLoader = sceneLoader;
    }
    
    public override void Enter()
    {
      $"Loading Main Menu State".Log(FeatureType.GameStateMachine);
      _loadingViewService.ShowScreen();
      _sceneLoader.LoadScene(Scenes.MainMenu, EnterHomeScreenState);
    }

    private void EnterHomeScreenState()
    {
      _loadingViewService.HideScreen();
      
      _stateMachine.Enter<MainMenuState>();
    }
  }
}