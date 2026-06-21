using Core.Crew.Factories;
using Core.Features.Animators.Systems;
using Core.Storage.Service;
using GameFiles.Code.Infrastructure.States.Factory;
using GameFiles.Code.Infrastructure.States.GameStates;
using GameFiles.Code.Infrastructure.States.StateMachines;
using GameFiles.Code.Infrastructure.Systems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.LifetimeScopes
{
    public class GameSceneLifetimeScope : SceneLifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            
            builder.Register<GameStateMachine>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<CoreEnterState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<CoreLoopState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<CrewVisualsFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            
            builder.Register<SystemFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            BindGameStorages(builder);
            BindStateFactory(builder);
            
            builder.RegisterBuildCallback(container =>
            {
                var gameStateMachine = container.Resolve<IGameStateMachine>();
                gameStateMachine.Enter<CoreEnterState>();
            });
        }
        
        private void BindGameStorages(IContainerBuilder builder)
        {
            builder.Register<GameStorageService>(Lifetime.Singleton).As<IGameStorageService>();
        }
        
        private void BindStateFactory(IContainerBuilder builder)
        {
            builder.Register<StateFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }
    }
}