using Entitas;

namespace Core.DestinationPoint.Systems
{
    public class SyncCrewDestinationPointActiveStateSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _points;

        public SyncCrewDestinationPointActiveStateSystem(GameContext game)
        {
            _points = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.DestinationPointView));
        }

        public void Execute()
        {
            foreach (var point in _points)
            {
                if (point.isActive != point.DestinationPointView.IsActive.CurrentValue)
                {
                    point.DestinationPointView.IsActive.Value = point.isActive;
                }
            }
        }
    }
}