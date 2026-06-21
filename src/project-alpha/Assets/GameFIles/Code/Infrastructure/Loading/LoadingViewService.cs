using GameFiles.Code.Common.StaticData;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Loading
{
    public class LoadingViewService : ILoadingViewService
    {
        private readonly IStaticDataService _staticDataService;
        private readonly IObjectResolver _container;

        private LoadingScreen _screen;

        public LoadingViewService(IStaticDataService staticDataService, IObjectResolver container)
        {
            _container = container;
            _staticDataService = staticDataService;
        }

        public void Init()
        {
            PrepareLoadingScreen();
        }

        public void ShowScreen()
        {
            _screen.On();
        }

        public void HideScreen()
        {
            _screen.Off();
        }

        private void PrepareLoadingScreen()
        {
            var prefab = _staticDataService.GetLoadingScreenPrefab();

            _screen = _container.Instantiate<LoadingScreen>(prefab);
            _screen.Init();
        }
    }
}