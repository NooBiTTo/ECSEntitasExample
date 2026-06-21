using Core.Crew.Behaviours;
using Core.DestinationPoint.Behaviours;
using Core.Features.Effects;
using Core.Pathfinding.Behaviours;
using Core.Roads.Behaviours;
using GameFiles.Code.Common.Windows;
using GameFiles.Code.Infrastructure.Loading;
using UnityEngine;

namespace GameFiles.Code.Common.StaticData
{
  public interface IStaticDataService
  {
    void LoadAll();
    GameObject GetWindowPrefab(WindowId id);
    LoadingScreen GetLoadingScreenPrefab();
    GameObject GetEffectPrefab(EffectId id);
    CrewAvatar GetCrewAvatarVisual();
    DestinationPointView GetDestinationPointPrefab();
    PathView GetPathViewPrefab();
  }
}