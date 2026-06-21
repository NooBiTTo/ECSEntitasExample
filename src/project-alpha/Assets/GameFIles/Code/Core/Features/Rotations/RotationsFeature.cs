using Core.Features.Rotations.Systems;
using GameFiles.Code.Infrastructure.Systems;

namespace Core.Features.Rotations
{
    public sealed class RotationsFeature : Feature
    {
        public RotationsFeature(ISystemFactory systems)
        {
            Add(systems.Create<RotateTowardsDirectionSystem>());
            Add(systems.Create<ApplyRotateToTransformSystem>());
        }
    }
}