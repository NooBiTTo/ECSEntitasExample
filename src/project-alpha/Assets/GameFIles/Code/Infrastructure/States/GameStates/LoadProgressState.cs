using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;
using GameFiles.Code.Progress.SaveLoad;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class LoadProgressState : SimpleState
  {
    private readonly IGameStateMachine _stateMachine;
    private readonly ISaveLoadService _saveLoadService;

    public LoadProgressState(
      IGameStateMachine stateMachine,
      ISaveLoadService saveLoadService)
    {
      _saveLoadService = saveLoadService;
      _stateMachine = stateMachine;
    }

    public override void Enter()
    {
      $"Load Progress State".Log(FeatureType.GameStateMachine);
      InitializeProgress();

      _stateMachine.Enter<ActualizeProgressState>();
    }

    private void InitializeProgress()
    {
      if (_saveLoadService.HasSavedProgress)
        _saveLoadService.LoadProgress();
      else
        CreateNewProgress();
    }

    private void CreateNewProgress()
    {
      _saveLoadService.CreateProgress();
      
      CreateMetaEntity.Empty()
        .With(x => x.isStorage = true)
        .AddGold(0);
    }
  }
}