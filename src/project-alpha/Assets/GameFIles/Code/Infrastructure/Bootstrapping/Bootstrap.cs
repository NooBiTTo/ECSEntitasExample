using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.GameStates;
using GameFiles.Code.Infrastructure.States.StateMachines;
using RSG;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

namespace GameFiles.Code.Infrastructure.Bootstrapping
{
    public class Bootstrap : MonoBehaviour, IInitializable
    {
        public LoggerInitializer LoggerInitializer;
        
        private IGameStateMachine _gameStateMachine;
        private ISceneLoader _sceneLoader;

        [Inject]
        private void Construct(IGameStateMachine gameStateMachine,
            ISceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }
        
        public void Initialize()
        {
            LoggerInitializer.Init();
            Promise.UnhandledException += LogPromiseException;
            _gameStateMachine.Enter<BootstrapState>();
        }
        
        private void LogPromiseException(object sender, ExceptionEventArgs e)
        {
            e.Exception
                .Setup()
                .AddFeatureType(FeatureType.Infrastructure)
                .AddLogType(LogType.Error)
                .Log();
        }
    }
}