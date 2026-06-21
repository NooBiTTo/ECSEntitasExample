using Core.Input.Services;
using Entitas;
using GameFiles.Code.Common.Extensions;

namespace Core.Input.Systems
{
    public class SetClickPositionSystem : IExecuteSystem
    {
        private readonly IGroup<InputEntity> _inputs;
        
        
        private readonly IInputService _inputService;

        public SetClickPositionSystem(InputContext input, IInputService inputService)
        {
            _inputService = inputService;
            _inputs = input.GetGroup(InputMatcher
                .AllOf(InputMatcher.ClickInput));
        }

        public void Execute()
        {
            foreach (var input in _inputs)
            {
                if(input.ClickInput == false)
                    continue;
                
                var clickPos = _inputService.GetScreenMousePosition();
                
                input.ReplaceClickPosition(clickPos);
            }
        }
    }
}