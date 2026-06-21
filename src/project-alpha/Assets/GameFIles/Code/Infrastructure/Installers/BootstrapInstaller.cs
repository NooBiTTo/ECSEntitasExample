using System;
using System.Linq;
using System.Reflection;
using Core.Cameras.CameraManagement;
using Core.Common.Collisions;
using Core.Common.Physics;
using Core.Common.Random;
using Core.Common.Time;
using Core.Features.Creatures;
using Core.Features.Effects;
using Core.Features.Effects.Factories;
using Core.Features.Ui.Factories;
using Core.Input.Services;
using Core.Levels;
using Entitas;
using GameFiles.Code.Common.StaticData;
using GameFiles.Code.Common.Windows;
using GameFiles.Code.Infrastructure.AssetManagement;
using GameFiles.Code.Infrastructure.Bootstrapping;
using GameFiles.Code.Infrastructure.Identifiers;
using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.States.Factory;
using GameFiles.Code.Infrastructure.States.GameStates;
using GameFiles.Code.Infrastructure.States.StateMachines;
using GameFiles.Code.Infrastructure.Systems;
using GameFiles.Code.Infrastructure.View.Factory;
using GameFiles.Code.Progress.Provider;
using GameFiles.Code.Progress.SaveLoad;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Installers
{
    public class BootstrapInstaller : MonoBehaviour, IInstaller, ICoroutineRunner
    {
        public Bootstrap Bootstrap;
        
        public void Install(IContainerBuilder builder)
        {
            BindBootstrap(builder);
            BindInputService(builder);
            BindInfrastructureServices(builder);
            BindAssetManagementServices(builder);
            BindCommonServices(builder);
            BindSystemFactory(builder);
            BindUIFactories(builder);
            BindContexts(builder);
            BindGameplayServices(builder);
            BindUIServices(builder);
            BindCoreFactories(builder);
            BindCoreFacades(builder);
            BindStateMachine(builder);
            BindStateFactory(builder);
            BindGameStates(builder);
            BindProgressServices(builder);
        }

        private void BindBootstrap(IContainerBuilder builder)
        {
            builder.RegisterInstance(Bootstrap).AsImplementedInterfaces();
        }

        private void BindStateMachine(IContainerBuilder builder)
        {
            builder.Register<GameStateMachine>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }

        private void BindStateFactory(IContainerBuilder builder)
        {
            builder.Register<StateFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }

        private void BindGameStates(IContainerBuilder builder)
        {
            builder.Register<BootstrapState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<LoadProgressState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<ActualizeProgressState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<LoadingMainMenuState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<MainMenuState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<LoadingCoreState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            
        }
        
        private void BindContexts(IContainerBuilder builder)
        {
            builder.RegisterInstance(Contexts.sharedInstance);
            builder.RegisterInstance(Contexts.sharedInstance.game);
            builder.RegisterInstance(Contexts.sharedInstance.input);
            builder.RegisterInstance(Contexts.sharedInstance.meta);
        }

        private void BindProgressServices(IContainerBuilder builder)
        {
            builder.Register<ProgressProvider>(Lifetime.Singleton).As<IProgressProvider>();
            builder.Register<SaveLoadService>(Lifetime.Singleton).As<ISaveLoadService>();
        }

        private void BindGameplayServices(IContainerBuilder builder)
        {
            builder.Register<StaticDataService>(Lifetime.Singleton).As<IStaticDataService>();
            builder.Register<LevelDataProvider>(Lifetime.Singleton).As<ILevelDataProvider>();
            builder.Register<EffectService>(Lifetime.Singleton).As<IEffectService>();
        }

        private void BindCoreFactories(IContainerBuilder builder)
        {
            builder.Register<EntityViewFactory>(Lifetime.Singleton).As<IEntityViewFactory>();
            builder.Register<EffectFactory>(Lifetime.Singleton).As<IEffectFactory>();
            builder.Register<NameBarFactory>(Lifetime.Singleton).As<INameBarFactory>();
        }
        
        private void BindCoreFacades(IContainerBuilder builder)
        {
            builder.Register<CreatureFacade>(Lifetime.Singleton).As<ICreatureFacade>();
        }
        
        private void BindSystemFactory(IContainerBuilder builder)
        {
            builder.Register<SystemFactory>(Lifetime.Singleton).As<ISystemFactory>();
        }
        
        private void BindInfrastructureServices(IContainerBuilder builder)
        {
            builder.RegisterInstance(this).AsImplementedInterfaces();
            builder.Register<CameraService>(Lifetime.Singleton).As<ICameraService>();
            builder.Register<LoadingViewService>(Lifetime.Singleton).As<ILoadingViewService>();
        }

        private void BindAssetManagementServices(IContainerBuilder builder)
        {
            builder.Register<AssetProvider>(Lifetime.Singleton).As<IAssetProvider>();
        }

        private void BindCommonServices(IContainerBuilder builder)
        {
            builder.Register<UnityRandomService>(Lifetime.Singleton).As<IRandomService>();
            builder.Register<CollisionRegistry>(Lifetime.Singleton).As<ICollisionRegistry>();
            builder.Register<PhysicsService>(Lifetime.Singleton).As<IPhysicsService>();
            builder.Register<UnityTimeService>(Lifetime.Singleton).As<ITimeService>();
            builder.Register<SceneLoader>(Lifetime.Singleton).As<ISceneLoader>();
        }

        private void BindInputService(IContainerBuilder builder)
        {
            builder.Register<StandaloneInputService>(Lifetime.Singleton).As<IInputService>();
        }

        private void BindUIServices(IContainerBuilder builder)
        {
            builder.Register<WindowService>(Lifetime.Singleton).As<IWindowService>();
        }

        private void BindUIFactories(IContainerBuilder builder)
        {
            builder.Register<WindowFactory>(Lifetime.Singleton).As<IWindowFactory>();
        }
    }
}