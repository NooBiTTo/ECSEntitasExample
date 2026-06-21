using Core.Input.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Input
{
  public class InputFeature : Feature
  {
    public InputFeature(ISystemFactory systems)
    {
      Add(systems.Create<InitializeInputSystem>());
      Add(systems.Create<EmitInputSystem>());
      Add(systems.Create<EmitTapSystem>());
      Add(systems.Create<SetClickPositionSystem>());
    }
  }
}