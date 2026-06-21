using Core.Input.Services;
using Entitas;
using GameFiles.Code.Common.Entity;
using UnityEngine;

namespace Core.Roads.Systems
{
    public class CreateGroundPointSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _roads;
        private readonly IGroup<InputEntity> _inputs;
        private readonly IInputService _inputService;


        public CreateGroundPointSystem(GameContext game, InputContext input, IInputService inputService)
        {
            _inputService = inputService;

            _inputs = input.GetGroup(InputMatcher.AllOf(
                InputMatcher.ClickInput,
                InputMatcher.SecondaryButton));
        }

        public void Execute()
        {
            foreach (var input in _inputs)
            {
                if (!input.ClickInput)
                    continue;

                var clickObj = _inputService.RayCastFromCamera(LayerMask.GetMask("Ground"));

                if (clickObj.collider == null)
                    continue;

                CreateGameEntity.GroundPoint(clickObj.point);
            }
        }
    }
}

