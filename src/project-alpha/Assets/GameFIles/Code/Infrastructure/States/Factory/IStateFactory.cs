using GameFiles.Code.Infrastructure.States.StateInfrastructure;

namespace GameFiles.Code.Infrastructure.States.Factory
{
  public interface IStateFactory
  {
    T GetState<T>() where T : class, IExitableState;
  }
}