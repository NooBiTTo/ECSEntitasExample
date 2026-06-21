using GameFiles.Code.Infrastructure.AssetManagement;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.View.Factory
{
    public class EntityViewFactory : IEntityViewFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly IObjectResolver _container;
        private readonly Vector3 _farAway = new(-999, 999, 0);

        public EntityViewFactory(IAssetProvider assetProvider, IObjectResolver container)
        {
            _assetProvider = assetProvider;
            _container = container;
        }
        
        public EntityBehaviour CreateViewForEntity(GameEntity entity)
        {
            EntityBehaviour viewPrefab = _assetProvider.LoadAsset<EntityBehaviour>(entity.ViewPath);
            EntityBehaviour view = _container.Instantiate(
                viewPrefab,
                _farAway,
                Quaternion.identity,
                parent: null);
            
            view.SetEntity(entity);

            return view;
        }

        public EntityBehaviour CreateViewForEntityFromPrefab(GameEntity entity)
        {
            EntityBehaviour view = _container.Instantiate(
                entity.ViewPrefab,
                _farAway,
                Quaternion.identity,
                parent: null);
            
            view.SetEntity(entity);

            return view;
        }
    }
}