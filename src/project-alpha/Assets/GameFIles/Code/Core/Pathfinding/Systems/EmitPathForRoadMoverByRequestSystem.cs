using System.Collections.Generic;
using System.Linq;
using Core.Pathfinding.Pathfinding;
using Entitas;
using GameFiles.Code.Common.Entity;
using UnityEngine;

namespace Core.Pathfinding.Systems
{
    public class CreatePathForRoadMoverByRequestSystem : IExecuteSystem
    {
        private IGroup<GameEntity> _requests;
        private readonly IGroup<GameEntity> _edges;
        private readonly IGroup<GameEntity> _nodes;

        public CreatePathForRoadMoverByRequestSystem(GameContext game)
        {
            _requests = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.CalculatePathRequest,
                GameMatcher.PathStartEdgeID,
                GameMatcher.PathStartWeight,
                GameMatcher.PathEndEdgeID,
                GameMatcher.PathEndWeight,
                GameMatcher.RoadMoverId
            ));
            
            _edges = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphEdge,
                GameMatcher.GraphEdgeFromID,
                GameMatcher.GraphEdgeToID,
                GameMatcher.GraphEdgeID,
                GameMatcher.GraphEdgeWeight));
            
            _nodes = game.GetGroup(GameMatcher.AllOf(
                GameMatcher.GraphNode,
                GameMatcher.GraphNodeID));
        }

        public void Execute()
        {
            foreach (var request in _requests)
            {
                request.isDestructed = true;
                var pathSegments = FindShortestPath(
                    request.PathStartEdgeID,
                    request.PathStartWeight,
                    request.PathEndEdgeID,
                    request.PathEndWeight);
                
                CreateGameEntity.GraphPath(pathSegments, request.RoadMoverId);
            }
        }
        
        private List<PathSegment> FindShortestPath(string startEdgeId,
            float startWeight,
            string endEdgeId,
            float endWeight)
        {
            GameEntity startEdge1 = null;
            GameEntity endEdge1 = null;
            GameEntity startEdge2 = null;
            GameEntity endEdge2 = null;
            
            var startWeight1 = startWeight;
            var endWeight1 = endWeight;
            
            foreach (var edge in _edges)
            {
                if (edge.GraphEdgeID == startEdgeId)
                {
                    startEdge1 = edge;
                }
                
                if (edge.GraphEdgeID == endEdgeId)
                {
                    endEdge1 = edge;
                }
            }
            
            foreach (var edge in _edges)
            {
                if (edge.GraphEdgeFromID == startEdge1.GraphEdgeToID
                    && edge.GraphEdgeToID == startEdge1.GraphEdgeFromID)
                {
                    startEdge2 = edge;
                }
                
                if (edge.GraphEdgeFromID == endEdge1.GraphEdgeToID
                    && edge.GraphEdgeToID == endEdge1.GraphEdgeFromID)
                {
                    endEdge2 = edge;
                }
            }
            
            var startWeight2 = startEdge2.GraphEdgeWeight * (1 - startWeight1 / startEdge1.GraphEdgeWeight);
            var endWeight2 = endEdge2.GraphEdgeWeight * (1 - endWeight1 / endEdge1.GraphEdgeWeight);
            
            
            var pathes = new List<List<PathSegment>>();
            pathes.Add(FindPath(startEdge1, startWeight1, endEdge1, endWeight1));
            pathes.Add(FindPath(startEdge2, startWeight2, endEdge2, endWeight2));
            pathes.Add(FindPath(startEdge1, startWeight1, endEdge2, endWeight2));
            pathes.Add(FindPath(startEdge2, startWeight2, endEdge1, endWeight1));
            
            var minPath = pathes
                .Where(x => x != null)
                .OrderBy(x => x
                    .Sum(s => s.Distance))
                .FirstOrDefault();

            return minPath != null ? minPath : null;
        }

        private List<PathSegment> FindPath(GameEntity startEdge, float startWeight, GameEntity endEdge, float endWeight)
        {
            string startNodeId = startEdge.GraphEdgeToID;
            string endNodeId = endEdge.GraphEdgeFromID;
            
            var path = DijkstraAlgorithm(startNodeId, endNodeId);
            
            if (path == null || !path.Any())
            {
                Debug.LogWarning("No path found between specified nodes");
                return null;
            }

            return ConvertPathToSegments(path, startEdge, startWeight, endEdge, endWeight);
        }

        private Dictionary<string, PathNode> DijkstraAlgorithm(string startNodeId, string endNodeId)
        {
            var pathNodes = new Dictionary<string, PathNode>();
            
            foreach (var node in _nodes)
            {
                pathNodes[node.GraphNodeID] = new PathNode
                {
                    NodeId = node.GraphNodeID,
                    Distance = float.MaxValue,
                    Visited = false,
                    PreviousNodeId = null,
                    EdgeFromPrevious = null
                };
            }
            
            pathNodes[startNodeId].Distance = 0;
            
            while (true)
            {
                string currentNodeId = null;
                float minDistance = float.MaxValue;
                
                foreach (var nodeEntry in pathNodes)
                {
                    if (!nodeEntry.Value.Visited && nodeEntry.Value.Distance < minDistance)
                    {
                        minDistance = nodeEntry.Value.Distance;
                        currentNodeId = nodeEntry.Key;
                    }
                }
                
                if (currentNodeId == null)
                    break;
                
                pathNodes[currentNodeId].Visited = true;
                
                var outgoingEdges = GetOutgoingEdges(currentNodeId);
                
                foreach (var edgeInfo in outgoingEdges)
                {
                    GameEntity edge = edgeInfo.edge;
                    string neighborId = edgeInfo.targetNodeId;
                    float edgeWeight = edgeInfo.weight;
                    
                    
                    if (pathNodes[neighborId].Visited)
                        continue;
                    
                    float newDistance = pathNodes[currentNodeId].Distance + edgeWeight;
                    
                    if (newDistance < pathNodes[neighborId].Distance)
                    {
                        pathNodes[neighborId].Distance = newDistance;
                        pathNodes[neighborId].PreviousNodeId = currentNodeId;
                        pathNodes[neighborId].EdgeFromPrevious = edge;
                    }
                    
                    if (currentNodeId == endNodeId)
                    {
                        break;
                    }
                }
            }
            
            if (pathNodes[endNodeId].Distance == float.MaxValue)
                return null;
            
            return pathNodes;
        }

        private List<(GameEntity edge, string targetNodeId, float weight)> GetOutgoingEdges(string nodeId)
        {
            var outgoingEdges = new List<(GameEntity edge, string targetNodeId, float weight)>();
            
            foreach (var edge in _edges)
            {
                if (edge.GraphEdgeFromID == nodeId)
                {
                    outgoingEdges.Add((edge, edge.GraphEdgeToID, edge.GraphEdgeWeight));
                }
            }
            
            return outgoingEdges;
        }

        private List<PathSegment> ConvertPathToSegments(Dictionary<string, PathNode> pathNodes, 
            GameEntity startEdge, float startWeight, 
            GameEntity endEdge, float endWeight)
        {
            var segments = new List<PathSegment>();
            if (startEdge.GraphEdgeID == endEdge.GraphEdgeID 
                && startWeight <= endWeight)
            {
                segments.Insert(0, new PathSegment
                {
                    EdgeId = startEdge.GraphEdgeID,
                    StartWeight = startWeight,
                    EndWeight = endWeight,
                    Distance = endWeight - startWeight
                });
            }
            else
            {
                segments.Insert(0, new PathSegment
                {
                    EdgeId = endEdge.GraphEdgeID,
                    StartWeight = 0,
                    EndWeight = endWeight,
                    Distance = endWeight
                });

                string currentNodeId = endEdge.GraphEdgeFromID;

                while (currentNodeId != null && pathNodes[currentNodeId].PreviousNodeId != null)
                {
                    string prevNodeId = pathNodes[currentNodeId].PreviousNodeId;
                    GameEntity edge = pathNodes[currentNodeId].EdgeFromPrevious;

                    float segmentStartWeight = 0;
                    float segmentEndWeight = edge.GraphEdgeWeight;

                    float distance = Mathf.Abs(segmentEndWeight - segmentStartWeight);

                    var segment = new PathSegment
                    {
                        EdgeId = edge.GraphEdgeID,
                        StartWeight = segmentStartWeight,
                        EndWeight = segmentEndWeight,
                        Distance = distance
                    };

                    segments.Insert(0, segment);

                    currentNodeId = prevNodeId;
                }

                segments.Insert(0, new PathSegment
                {
                    EdgeId = startEdge.GraphEdgeID,
                    StartWeight = startWeight,
                    EndWeight = startEdge.GraphEdgeWeight,
                    Distance = startEdge.GraphEdgeWeight - startWeight
                });
            }


            return segments;
        }

        private class PathNode
        {
            public string NodeId { get; set; }
            public float Distance { get; set; }
            public bool Visited { get; set; }
            public string PreviousNodeId { get; set; }
            public GameEntity EdgeFromPrevious { get; set; }
        }
    }
}
