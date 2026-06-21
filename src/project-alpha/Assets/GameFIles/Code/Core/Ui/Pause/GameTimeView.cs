using Core.Storage.Service;
using R3;
using TMPro;
using UnityEngine;
using VContainer;

namespace Core.Ui.Pause
{
    public class GameTimeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _timer;
        private IGameStorageService _gameStorageService;

        [Inject]
        private void Construct(IGameStorageService gameStorageService)
        {
            _gameStorageService = gameStorageService;
        }

        private void Awake()
        {
            _gameStorageService.GameTime
                .Subscribe(time => _timer.text = GetTimeText(time))
                .AddTo(this);
        }

        private string GetTimeText(float time)
        {
            const float maxTime = 24 * 60f;
            float cyclicTime = time % maxTime;
            
            int minutes = Mathf.FloorToInt(cyclicTime / 60);
            int seconds = Mathf.FloorToInt(cyclicTime % 60);
            
            return $"{minutes:00}:{seconds:00}";
        }
    }
}