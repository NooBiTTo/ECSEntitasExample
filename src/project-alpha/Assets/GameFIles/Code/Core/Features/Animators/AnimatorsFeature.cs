using Core.Features.Animators.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Animators
{
    public sealed class AnimatorsFeature : Feature
    {
        public AnimatorsFeature(ISystemFactory systems)
        {
            Add(systems.Create<ApplyMoveAnimatorSystem>());
        }
    }
}