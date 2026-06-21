using System;
using System.Collections.Generic;
using Core.Crew.Behaviours;
using Core.DestinationPoint.Behaviours;
using Core.Features.Effects;
using Core.Pathfinding.Behaviours;
using GameFiles.Code.Common.Windows;
using GameFiles.Code.Infrastructure.Loading;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using UnityEngine;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

namespace GameFiles.Code.Common.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private Dictionary<WindowId, GameObject> _windowPrefabsById;
        private Dictionary<EffectId, GameObject> _effectPrefabsById;
        private LoadingScreen _loadingScreenPrefab;
        private CrewAvatar _crewAvatarVisualPrefab;
        private DestinationPointView _destinationPointPrefab;
        private PathView _pathPrefab;

        public void LoadAll()
        {
            LoadWindows();
            LoadEffects();
            LoadScreens();
            LoadCrewAvatarPrefab();
            LoadDestinationPointPrefab();
            LoadPathPrefab();
        }

        public GameObject GetWindowPrefab(WindowId id) =>
            _windowPrefabsById.TryGetValue(id, out GameObject prefab)
                ? prefab
                : throw new Exception($"Prefab config for window {id} was not found");

        public GameObject GetEffectPrefab(EffectId id) =>
            _effectPrefabsById.TryGetValue(id, out GameObject prefab)
                ? prefab
                : throw new Exception($"Prefab config for effect {id} was not found");

        public LoadingScreen GetLoadingScreenPrefab()
            => _loadingScreenPrefab;

        public CrewAvatar GetCrewAvatarVisual() => _crewAvatarVisualPrefab;
        public DestinationPointView GetDestinationPointPrefab() => _destinationPointPrefab;
        public PathView GetPathViewPrefab() => _pathPrefab;

        private void LoadScreens()
        {
            _loadingScreenPrefab = Resources
                .Load<LoadingScreen>("UI/Loading/loadingScreen");
        }

        private void LoadWindows()
        {
            "Load windows from Resources".Setup().AddFeatureType(FeatureType.Infrastructure).AddLogType(LogType.Default)
                .Log();
        }

        private void LoadEffects()
        {
            "Load loading screen from Resources".Setup().AddFeatureType(FeatureType.Infrastructure).AddLogType(LogType.Default)
                .Log();
        }

        private void LoadCrewAvatarPrefab()
        {
            _crewAvatarVisualPrefab = Resources.Load<CrewAvatar>("CrewAvatar");
        }

        private void LoadDestinationPointPrefab()
        {
            _destinationPointPrefab = Resources.Load<DestinationPointView>("DestinationPoint");
        }

        private void LoadPathPrefab()
        {
            _pathPrefab = Resources.Load<PathView>("PathVisual");
        }
    }
}