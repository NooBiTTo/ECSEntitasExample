using Core.Input.Services;
using Entitas;
using GameFiles.Code.Common.Extensions;

namespace Core.Input.Systems
{
    public class EmitTapSystem : IExecuteSystem
    {
        private readonly IGroup<InputEntity> _inputs;
        private readonly IInputService _inputService;

        public EmitTapSystem(InputContext input, IInputService inputService)
        {
            _inputService = inputService;
            _inputs = input.GetGroup(InputMatcher
                .AllOf(InputMatcher.Input));
        }

        public void Execute()
        {
            foreach (var input in _inputs)
            {
                var mainClicked = _inputService.GetLeftMouseButtonDown();
                var secondaryClicked = _inputService.GetRightMouseButtonDown();
                
                input.ReplaceClickInput(mainClicked || secondaryClicked)
                    .With(x => x.isMainButton = mainClicked)
                    .With(x => x.isSecondaryButton = secondaryClicked);
            }
        }
    }
}