using Core.Features.Ui.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Ui
{
    public sealed class UiFeature : Feature
    {
        public UiFeature(ISystemFactory systems)
        {
            Add(systems.Create<UpdateNameBarSystem>());
        }
    }
}