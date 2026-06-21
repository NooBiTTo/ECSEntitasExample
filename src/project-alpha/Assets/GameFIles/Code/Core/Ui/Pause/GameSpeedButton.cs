using GameFiles.Code.Common.Entity;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Ui.Pause
{
    public class GameSpeedButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private EGameSpeed _gameSpeed;

        private void Awake()
        {
            _button.OnClickAsObservable()
                .Subscribe(_ => OnClick())
                .AddTo(this);
        }

        private void OnClick()
        {
            CreateGameEntity.ChangeGameSpeedRequest(_gameSpeed);
        }
    }
}