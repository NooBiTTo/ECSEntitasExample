using System.Collections.Generic;
using Entitas;

namespace Core.Features.Animators.Systems
{
    public class DeselectSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _selected;
        private readonly List<GameEntity> _buffer = new List<GameEntity>(1);


        public DeselectSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.DeselectRequest))
                ;
            
            _selected = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Selected));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                
                foreach (var selected in _selected.GetEntities(_buffer))
                {
                    selected.isSelected = false;
                }
            }
        }
    }
}