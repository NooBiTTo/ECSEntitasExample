using System.Collections.Generic;
using Entitas;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;

namespace Core.Features.Lifetime.Systems.Logs
{
    public class __MarkDeadLogSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _entities;
        private readonly List<GameEntity> _buffer = new(128);

        public __MarkDeadLogSystem(GameContext game)
        {
            _entities = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.CurrentHp,
                    GameMatcher.MaxHp)
                .NoneOf(GameMatcher.Dead));
        }

        public void Execute()
        {
            foreach (GameEntity entity in _entities.GetEntities(_buffer))
            {
                if (entity.CurrentHp <= 0)
                {
                    $"{entity.Name()} died"
                        .Setup()
                        .AddFeatureType(FeatureType.Core)
                        .Log()
                        ;
                }
            }
        }
    }
}