using Entitas;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;

namespace Core.Common.Logs.Systems
{
    public class LogValueSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _requests;
        
        private readonly IGroup<GameEntity> _players;
        private readonly IGroup<GameEntity> _enemies;
        
        private readonly GameContext _game;

        public LogValueSystem(GameContext game)
        {
            _game = game;
            _requests = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.Log,
                    GameMatcher.LogValue));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;

                switch (request.LogValue)
                {
                    case "id":
                        LogCreatureIds();
                        break;
                    default:
                        $"There is no such log value: {request.LogValue}"
                            .Setup()
                            .AddFeatureType(FeatureType.Core)
                            .AddLogType(LogType.Error)
                            .Log();
                        break;
                }
            }
        }

        private void LogCreatureIds()
        {
            var log = "";
            
            foreach (var player in _players)
            {
                log += player.Name();
                log += "\n";
            }
            
            foreach (var enemy in _enemies)
            {
                log += enemy.Name();
                log += "\n";
            }
            
            log.Setup()
                .AddFeatureType(FeatureType.Core)
                .AddLogType(LogType.Default)
                .Log();
        }
    }
}