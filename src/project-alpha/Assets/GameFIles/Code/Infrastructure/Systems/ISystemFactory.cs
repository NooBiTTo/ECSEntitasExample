using Entitas;

namespace GameFiles.Code.Infrastructure.Systems
{
  public interface ISystemFactory
  {
    T Create<T>() where T : ISystem;
    public T Create<T, TParam>(TParam param) where T : ISystem;
  }
}