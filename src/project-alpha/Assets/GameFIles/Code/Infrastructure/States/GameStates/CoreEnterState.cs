using Core;
using Core.Features.Creatures;
using Core.Levels;
using Core.Roads.Behaviours;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Infrastructure.States.StateInfrastructure;
using GameFiles.Code.Infrastructure.States.StateMachines;
using UnityEngine;

namespace GameFiles.Code.Infrastructure.States.GameStates
{
    public class CoreEnterState : SimpleState
    {
        private CoreFeature _coreFeature;

        private readonly IGameStateMachine _stateMachine;
        private readonly GameContext _game;
        private readonly ILevelDataProvider _levelDataProvider;
        private readonly ICreatureFacade _creatureFacade;

        public CoreEnterState(
            IGameStateMachine stateMachine,
            ILevelDataProvider levelDataProvider,
            ICreatureFacade creatureFacade,
            GameContext game)
        {
            _creatureFacade = creatureFacade;
            _levelDataProvider = levelDataProvider;
            _stateMachine = stateMachine;
            _game = game;
        }

        public override void Enter()
        {
            $"Core Enter State".Log(FeatureType.GameStateMachine);
            _game.CreateEntity().AddIngameDeltaTime(0);
            _game.CreateEntity().AddIngameTime(0);
            _game.CreateEntity().AddIngameTimeScale(1);
            _game.CreateEntity().AddGameSpeed(EGameSpeed.Normal);

            var nodes = GameObject.FindObjectsOfType<Crossroad>();
            foreach (var graphNode in nodes)
            {
                CreateGameEntity.GraphNode(graphNode);
            }

            var edges = GameObject.FindObjectsOfType<Road>();
            foreach (var graphEdge in edges)
            {
                CreateGameEntity.GraphEdge(graphEdge);
            }

            _stateMachine.Enter<CoreLoopState>();
        }
    }
}