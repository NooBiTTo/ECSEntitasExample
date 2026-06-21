using Entitas;
using GameFiles.Code.Common.Entity;

namespace Core.Input.Systems
{
  public class InitializeInputSystem : IInitializeSystem
  {
    public void Initialize()
    {
      CreateInputEntity.Empty()
        .isInput = true;
    }
  }
}