using GameFiles.Code.Common.StaticData;
using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class BootstrapState : SimpleState
  {
    private readonly IGameStateMachine _stateMachine;
    private readonly IStaticDataService _staticDataService;
    private readonly ILoadingViewService _loadingViewService;

    public BootstrapState(
      IGameStateMachine stateMachine, 
      IStaticDataService staticDataService,
      ILoadingViewService loadingViewService)
    {
      _loadingViewService = loadingViewService;
      _stateMachine = stateMachine;
      _staticDataService = staticDataService;
    }
    
    public override void Enter()
    {
      $"Bootstrap State".Log(FeatureType.GameStateMachine);
      
      _staticDataService.LoadAll();
      
      _loadingViewService.Init();
      _loadingViewService.ShowScreen();
      
      _stateMachine.Enter<LoadProgressState>();
    }
  }
}