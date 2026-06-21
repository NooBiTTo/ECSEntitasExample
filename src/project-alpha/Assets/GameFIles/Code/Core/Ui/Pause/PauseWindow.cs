using Core.Common.Time;
using GameFiles.Code.Common.Windows;
using GameFiles.Code.Infrastructure.States.GameStates;
using GameFiles.Code.Infrastructure.States.StateMachines;
using UnityEngine.UI;
using VContainer;

namespace Core.Ui.Pause
{
    public class PauseWindow : BaseWindow
    {
        public Button Continue;
        public Button MainMenu;
        
        private ITimeService _time;
        private IGameStateMachine _gameStateMachine;
        private IWindowService _windowService;

        [Inject]
        private void Construct(
            ITimeService time,
            IGameStateMachine gameStateMachine,
            IWindowService windowService
            )
        {
            _windowService = windowService;
            _gameStateMachine = gameStateMachine;
            _time = time;

            Id = WindowId.PauseWindow;
        }

        protected override void Initialize()
        {
            Continue.onClick.AddListener(OnContinue);
            MainMenu.onClick.AddListener(OnMainMenu);
            
            _time.StopTime();
        }

        private void OnContinue()
        {
            _windowService.Close(WindowId.PauseWindow);
            _time.StartTime();
        }

        private void OnMainMenu()
        {
            _gameStateMachine.Enter<LoadingMainMenuState>();
        }
    }
}