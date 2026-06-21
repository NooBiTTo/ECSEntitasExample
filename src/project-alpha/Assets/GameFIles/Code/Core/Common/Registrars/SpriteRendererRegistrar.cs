using GameFiles.Code.Infrastructure.View.Registrars;
using UnityEngine;

namespace Core.Common.Registrars
{
  public class SpriteRendererRegistrar : EntityComponentRegistrar
  {
    public SpriteRenderer SpriteRenderer;

    public override void RegisterComponents()
    {
      Entity.AddSpriteRenderer(SpriteRenderer);
    }

    public override void UnregisterComponents()
    {
      if (Entity.hasSpriteRenderer)
        Entity.RemoveSpriteRenderer();
    }
  }
}