using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class LoadingCoreState : SimplePayloadState<string>
  {
    private readonly IGameStateMachine _stateMachine;
    private readonly ISceneLoader _sceneLoader;

    public LoadingCoreState(IGameStateMachine stateMachine, ISceneLoader sceneLoader)
    {
      _stateMachine = stateMachine;
      _sceneLoader = sceneLoader;
    }
    
    public override void Enter(string sceneName)
    {
      $"Loading Core State".Log(FeatureType.GameStateMachine);
      _sceneLoader.LoadScene(sceneName);
    }
  }
}