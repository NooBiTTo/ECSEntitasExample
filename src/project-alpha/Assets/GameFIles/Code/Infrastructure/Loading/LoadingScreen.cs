using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Common.StaticData;
using GameFiles.Code.Infrastructure.Ui;
using UnityEngine;

namespace GameFiles.Code.Infrastructure.Loading
{
    public class LoadingScreen : MonoBehaviour
    {
        public CanvasSortOrderSetter CanvasSortOrderSetter;
        public CanvasGroup CanvasGroup;

        public void Init()
        {
            CanvasSortOrderSetter.Init();
        }
        
        public void On()
        {
            CanvasGroup.DOEnable(UiStaticData.EnableDuration);
        }

        public void Off()
        {
            CanvasGroup.DODisable(UiStaticData.DisableDuration);
        }
    }
}