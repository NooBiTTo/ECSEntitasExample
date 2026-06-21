using System.Collections.Generic;
using System.Linq;
using Core.Roads.Behaviours;
using Entitas;
using GameFiles.Code.Common.Entity;
using UnityEngine;

namespace Core.Roads.Systems
{
    public class CreateDestinationPointForGroundPointSystem : IExecuteSystem
    {
        private readonly IGroup<GameEntity> _roads;
        private readonly IGroup<GameEntity> _points;


        public CreateDestinationPointForGroundPointSystem(GameContext game)
        {
            _points = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.GroundPoint));

            _roads = game.GetGroup(GameMatcher
                .AllOf(
                    GameMatcher.RoadView));
        }

        public void Execute()
        {
            foreach (var point in _points)
            {
                point.isDestructed = true;
                
                List<(GameEntity road, RoadPointData cPoint)> closestPoints = new List<(GameEntity road, RoadPointData cPoint)>();
                foreach (var road in _roads)
                {
                    closestPoints.Add((road, road.RoadView.GetClosestPointOnSpline(point.GroundPoint)));
                }

                var closestPoint = closestPoints
                    .OrderBy(x => Vector3.Distance(x.cPoint.Position, point.GroundPoint))
                    .First();
                
                CreateGameEntity.MoveDestinationPointRequest(closestPoint.road.RoadView.Id, closestPoint.road.RoadView.LengthToWeight(closestPoint.cPoint.Distance));
            }
        }
    }
}