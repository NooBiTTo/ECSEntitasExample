using Core.Input.Services;
using Entitas;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Selection;

namespace Core.Features.Animators.Systems
{
    public class EmitRequestToSelectObjectOnClickSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _selectables;
        private readonly IGroup<InputEntity> _inputs;
        private readonly IInputService _inputService;

        public EmitRequestToSelectObjectOnClickSystem(GameContext game, InputContext input,
            IInputService inputService)
        {
            _inputService = inputService;
            _selectables = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.SelectableObject,
                    GameMatcher.Id));

            _inputs = input.GetGroup(InputMatcher
                .AllOf(
                    InputMatcher.ClickInput,
                    InputMatcher.MainButton
                ));
        }

        public void Execute()
        {
            foreach (var input in _inputs)
            {
                if (!input.ClickInput)
                    continue;

                var clickObj = _inputService.RayCastFromCamera();

                if (clickObj.collider == null)
                    continue;

                if (clickObj.collider.gameObject.TryGetComponent<EntityBehaviourLink>(out var entityLink) == false)
                    continue;

                if (_selectables.ContainsEntity(entityLink.EntityBehaviour.Entity) == false)
                    continue;

                CreateGameEntity.SelectObjectRequest(entityLink.EntityBehaviour.Entity.Id);
            }
        }
    }
}