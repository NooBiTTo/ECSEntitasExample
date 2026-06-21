using Core.Features.Ui.Factories;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using UnityEngine;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

namespace Core.Features.Creatures
{
    public class CreatureFacade : ICreatureFacade
    {
        private readonly INameBarFactory _nameBarFactory;

        public CreatureFacade(
            INameBarFactory nameBarFactory)
        {
            _nameBarFactory = nameBarFactory;
        }
        
        public GameEntity CreateMob(Vector3 at)
        {
            // var mob = _enemyFactory.CreateMob(at);
            var mob = CreateEntity.Empty();
            var nameBar = _nameBarFactory.Create(at, mob.Id);

            $"Create Mob {mob.Name()}"
                .Setup()
                .AddFeatureType(FeatureType.Core)
                .AddLogType(LogType.Default)
                .Log();
            
            return mob;
        }
    }
}