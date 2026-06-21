using Core.Common.Time;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Infrastructure.Systems;

namespace GameFiles.Code.Meta.Features.Simulation.Systems
{
  public class EmitTickSystem : TimerExecuteSystem
  {
    private readonly float _interval;

    public EmitTickSystem(float interval, ITimeService time) : base(interval, time)
    {
      _interval = interval;
    }

    protected override void Execute()
    {
      CreateMetaEntity.Empty()
        .AddTick(_interval);
    }
  }
}