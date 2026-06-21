using Core.Cameras;
using Core.Common.Logs;
using Core.Crew;
using Core.DestinationPoint;
using Core.Features.Animators;
using Core.Features.Cooldowns;
using Core.Features.GameSpeed;
using Core.Features.IngameTime;
using Core.Features.Lifetime;
using Core.Features.Processes;
using Core.Features.Rotations;
using Core.Features.Ui;
using Core.Input;
using Core.Pathfinding;
using Core.Roads;
using GameFiles.Code.Common.Windows.Systems;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Infrastructure.View;

namespace Core
{
  public class CoreFeature : Feature
  {
    public CoreFeature(ISystemFactory systems)
    {
      Add(systems.Create<IngameTimeFeature>());
      Add(systems.Create<InputFeature>());
      Add(systems.Create<BindViewFeature>());

      Add(systems.Create<OpenWindowByRequestSystem>());
      Add(systems.Create<CloseWindowByRequestSystem>());
      
      Add(systems.Create<DeathFeature>());
      
      Add(systems.Create<ProcessesFeature>());

      Add(systems.Create<CamerasFeature>());
      
      Add(systems.Create<RotationsFeature>());
      Add(systems.Create<CooldownsFeature>());
      
      Add(systems.Create<AnimatorsFeature>());
      Add(systems.Create<UiFeature>());
      
      Add(systems.Create<GameSpeedFeature>());
      
      Add(systems.Create<SelectionFeature>());
      Add(systems.Create<CrewFeature>());
      Add(systems.Create<DestinationPointFeature>());
      Add(systems.Create<PathfindingFeature>());
      Add(systems.Create<RoadsFeature>());
      
      Add(systems.Create<LogFeature>());
    }
  }
}