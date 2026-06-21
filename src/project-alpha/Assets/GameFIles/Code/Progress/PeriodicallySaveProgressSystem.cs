using Core.Common.Time;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Progress.SaveLoad;

namespace GameFiles.Code.Progress
{
  public class PeriodicallySaveProgressSystem : TimerExecuteSystem
  {
    private readonly ISaveLoadService _saveLoadService;

    public PeriodicallySaveProgressSystem(float executeIntervalSeconds, ITimeService time,
      ISaveLoadService saveLoadService) : base(executeIntervalSeconds, time)
    {
      _saveLoadService = saveLoadService;
    }

    protected override void Execute()
    {
      _saveLoadService.SaveProgress();
    }
  }
}