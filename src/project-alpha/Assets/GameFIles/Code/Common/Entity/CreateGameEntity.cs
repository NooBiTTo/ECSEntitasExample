using System.Collections.Generic;
using Core.Pathfinding.Pathfinding;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Identifiers;
using UnityEngine;
using GUID = GameFiles.Code.Infrastructure.Identifiers.GUID;

namespace GameFiles.Code.Common.Entity
{
    public static class CreateGameEntity
    {
        public static GameEntity Empty() =>
            Contexts.sharedInstance.game.CreateEntity();

        private static GameEntity ChangeRequest() => Empty().With(x => x.isChangeRequest = true);

        public static GameEntity ChangeGameSpeedRequest(EGameSpeed gameSpeed)
        {
            return ChangeRequest()
                    .AddChangeGameSpeed(gameSpeed)
                ;
        }

        public static GameEntity ChangeIngameTimeScaleRequest(float timeScale)
        {
            return ChangeRequest()
                    .AddChangeIngameTimeScale(timeScale)
                ;
        }

        public static GameEntity GraphNode(IGraphNode graphNode)
        {
            return Empty()
                    .With(x => x.isGraphNode = true)
                    .AddGraphNodeID(graphNode.Id)
                    .AddWorldPosition(graphNode.Position)
                ;
        }

        public static GameEntity GraphEdge(IGraphEdge graphEdge)
        {
            return Empty()
                    .With(x => x.isGraphEdge = true)
                    .AddGraphEdgeID(graphEdge.Id)
                    .AddGraphEdgeFromID(graphEdge.From)
                    .AddGraphEdgeToID(graphEdge.To)
                    .AddGraphEdgeWeight(graphEdge.Weight)
                ;
        }

        public static GameEntity CalculatePathRequest(string startEdgeId, float startWeight, string endEdgeId, float endWeight)
        {
            return Empty()
                    .With(x => x.isCalculatePathRequest = true)
                    .AddPathStartEdgeID(startEdgeId)
                    .AddPathStartWeight(startWeight)
                    .AddPathEndEdgeID(endEdgeId)
                    .AddPathEndWeight(endWeight)
                ;
        }

        public static GameEntity GraphPath(List<PathSegment> pathSegments, int roadMoverId)
        {
            return Empty()
                    .With(x => x.isGraphPath = true)
                    .AddGraphPathSegments(pathSegments)
                    .AddRoadMoverId(roadMoverId)
                ;
        }

        public static GameEntity Crew(string radioCode)
        {
            //TODO: Make factory
            string guid = GUID.Next();
            int id = ID.Next();
            return Empty()
                    .With(x => x.isCrew = true)
                    .With(x => x.isRoadMover = true)
                    .With(x => x.isSelectableObject = true)
                    .AddCrewGUID(guid)
                    .AddGuid(guid)
                    .AddCrewRadioCode(radioCode)
                    .AddId(id)
                    .AddRoadMoverId(id)
                    .AddSpeed(5f)
                ;
        }
        
        public static GameEntity StartMoveRoadMoverRequest(int roadMoverId, string endEdgeId, float endWeight)
        {
            return Empty()
                    .With(x => x.isMoveRoadMoverRequest = true)
                    .AddPathEndEdgeID(endEdgeId)
                    .AddPathEndWeight(endWeight)
                    .AddRoadMoverId(roadMoverId)
                ;
        }

        public static GameEntity DeselectRequest()
        {
            return Empty()
                .With(x => x.isDeselectRequest = true)
                ;
        }

        public static GameEntity CreateCrewVisualRequest(string crewGUID, string edgeID, float edgeWeight)
        {
            return Empty()
                    .With(x => x.isCreateAvatarVisualRequest = true)
                    .AddCrewGUID(crewGUID)
                    .AddGraphEdgeID(edgeID)
                    .AddGraphEdgeWeight(edgeWeight)
                ;
        }
        public static GameEntity CreateCrewDestinationPointRequest(int moverId)
        {
            return Empty()
                    .With(x => x.isCreateDestinationPointViewRequest = true)
                    .AddRoadMoverId(moverId)
                ;
        }

        public static GameEntity AttachAvatarToCrewRequest(string requestCrewGuid, int crewVisualCrewAvatarID)
        {
            return Empty()
                    .With(x => x.isAttachAvatarToCrewRequest = true)
                    .AddCrewGUID(requestCrewGuid)
                    .AddCrewAvatarID(crewVisualCrewAvatarID)
                ;
        }

        public static GameEntity SelectObjectRequest(int entityId)
        {
            DeselectRequest();
            
            return Empty()
                .With(x => x.isSelectRequest = true)
                .AddSelectableObjectId(entityId)
                ;
        }

        public static GameEntity GroundPoint(Vector3 position)
        {
            return Empty()
                .AddGroundPoint(position)
                ;
        }

        public static GameEntity MoveDestinationPointRequest(string edgeId, float weight)
        {
            return Empty().With(x => x.isMoveDestinationPointRequest = true)
                .With(x => x.isChangeRequest = true)
                .AddGraphEdgeID(edgeId)
                .AddGraphEdgeWeight(weight);
        }

        public static GameEntity CreatePathViewRequest(int moverId)
        {
            return Empty()
                    .With(x => x.isCreateGraphPathViewRequest = true)
                    .AddRoadMoverId(moverId)
                ;
        }
    }
}