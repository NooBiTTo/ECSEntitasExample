using GameFiles.Code.Common.Destruct;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Meta;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
  public class MainMenuState : EndOfFrameExitState
  {
    private readonly ISystemFactory _systems;
    private readonly MetaContext _metaContext;

    private MetaFeature _metaFeature;
    private ProcessDestructedFeature _processDestructedFeature;

    public MainMenuState(
      ISystemFactory systems, 
      MetaContext metaContext)
    {
      _metaContext = metaContext;
      _systems = systems;
    }
    
    public override void Enter()
    {
      $"Main Menu State".Log(FeatureType.GameStateMachine);
      _metaFeature = _systems.Create<MetaFeature>();
      _metaFeature.Initialize();
      
      _processDestructedFeature = _systems.Create<ProcessDestructedFeature>();
    }

    protected override void OnUpdate()
    {
      _metaFeature.Execute();
      _metaFeature.Cleanup();
      
      _processDestructedFeature.Execute();
      _processDestructedFeature.Cleanup();
    }

    protected override void ExitOnEndOfFrame()
    {
      _metaFeature.DeactivateReactiveSystems();
      _metaFeature.ClearReactiveSystems();
      
      _processDestructedFeature.DeactivateReactiveSystems();
      _processDestructedFeature.ClearReactiveSystems();

      DestructEntities();
      
      _metaFeature.Cleanup();
      _metaFeature.TearDown();
      _metaFeature = null;
      
      _processDestructedFeature.Cleanup();
      _processDestructedFeature.TearDown();
      _processDestructedFeature = null;
    }
    
    private void DestructEntities()
    {
      foreach (MetaEntity entity in _metaContext.GetEntities()) 
        entity.isDestructed = true;
    }
  }
}