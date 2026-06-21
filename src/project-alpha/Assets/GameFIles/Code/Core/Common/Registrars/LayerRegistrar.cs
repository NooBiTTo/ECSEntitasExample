using Core.Common.Layers;
using GameFiles.Code.Infrastructure.View.Registrars;

namespace Core.Common.Registrars
{
    public class LayerRegistrar : EntityComponentRegistrar
    {
        public Layer Layer;

        public override void RegisterComponents()
        {
            Entity.AddLayer(Layer);
        }

        public override void UnregisterComponents()
        {
            if (Entity.hasLayer)
                Entity.RemoveLayer();
        }
    }
}