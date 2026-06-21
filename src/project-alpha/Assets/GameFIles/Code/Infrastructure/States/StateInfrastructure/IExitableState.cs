using RSG;

namespace GameFiles.Code.Infrastructure.States.StateInfrastructure
{
  public interface IExitableState
  {
    IPromise BeginExit();
    void EndExit();
  }
}