using System;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Meta.Features.Simulation;
using GameFiles.Code.Progress.Data;
using GameFiles.Code.Progress.Provider;
using GameFiles.Code.Progress.SaveLoad;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class ActualizeProgressState : SimpleState
  {
    private readonly IGameStateMachine _stateMachine;
    private readonly IProgressProvider _progressProvider;
    private readonly ISystemFactory _systemFactory;
    private ActualizationFeature _actualizationFeature;
    private readonly TimeSpan _twoDays = TimeSpan.FromDays(2);
    private readonly ISaveLoadService _saveLoadService;

    public ActualizeProgressState(
      IGameStateMachine stateMachine,
      IProgressProvider progressProvider,
      ISaveLoadService saveLoadService,
      ISystemFactory systemFactory)
    {
      _saveLoadService = saveLoadService;
      _stateMachine = stateMachine;
      _progressProvider = progressProvider;
      _systemFactory = systemFactory;
    }
    
    public override void Enter()
    {
      _actualizationFeature = _systemFactory.Create<ActualizationFeature>();
      
      ActualizeProgress(_progressProvider.ProgressData);
      _stateMachine.Enter<LoadingMainMenuState>();
    }

    private void ActualizeProgress(ProgressData data)
    {
      $"Actualizing State".Log(FeatureType.GameStateMachine);
      _actualizationFeature.Initialize();
      _actualizationFeature.DeactivateReactiveSystems();
      
      
      _saveLoadService.SaveProgress();
    }

    protected override void Exit()
    {
      _actualizationFeature.Cleanup();
      _actualizationFeature.TearDown();
      _actualizationFeature = null;
    }
  }
}