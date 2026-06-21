#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Common.Registrars;
using Core.Roads;
using Core.Roads.Behaviours;
using Dreamteck.Splines;
using GameFiles.Code.Infrastructure.View;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameFiles.Editor
{
    public class CrossroadsToolsEditorMenu : OdinEditorWindow
    {
        private const string RoadRegistrarsHolderName = "RoadRegistrarsHolder";

        [MenuItem("Tools/Core Gameplay/Crossroads/Reconnect Crossroads and Roads (Dreamteck Splines)")]
        private static async Task UPDTask()
        {
            DestroyHolder();
            await Task.Yield();
            
            EditorUtility.DisplayProgressBar("Updating Crossroads", "Adding crossroads to spline nodes...", 0.33f);
            AddCrossroadsToSplineNodes();
            await Task.Yield(); // Позволяет другим операциям выполниться

            EditorUtility.DisplayProgressBar("Updating Crossroads", "Connecting roads to spline computers...", 0.66f);
            ConnectRoadsToSplineComputers();
            await Task.Yield();

            EditorUtility.DisplayProgressBar("Updating Crossroads", "Renaming all roads...", 1f);
            RenameAllRoads();
            await Task.Yield();
                
            EditorUtility.ClearProgressBar();
            Debug.Log("UPD completed successfully!");
        }

        private static void DestroyHolder()
        {
            var holder = GameObject.Find(RoadRegistrarsHolderName);
            if (holder != null)
            {
                DestroyImmediate(holder.gameObject);
            }
        }

        private static void AddCrossroadsToSplineNodes()
        {
            RemoveAllCrossroads();
            var nodeConnectors = FindObjectsByType<Node>(FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None);
            for (int index = 0; index < nodeConnectors.Length; index++)
            {
                Node nodeConnector = nodeConnectors[index];
                var crossroad = nodeConnector.gameObject.AddComponent<Crossroad>();
                crossroad.Id = index.ToString();
                crossroad.name = $"N({crossroad.Id})";
                crossroad.Node = nodeConnector;

                var registrar = crossroad.gameObject.AddComponent<CrossroadRegistrar>();
                var entityBehaviour = crossroad.gameObject.AddComponent<EntityBehaviour>();
                var selfInitializer = crossroad.gameObject.AddComponent<SelfInitializedEntityView>();
                var transformRegistrar = crossroad.gameObject.AddComponent<TransformRegistrar>();
                registrar.EntityView = entityBehaviour;
                registrar.m_Crossroad = crossroad;
                selfInitializer.EntityBehaviour = entityBehaviour;
                transformRegistrar.EntityView = entityBehaviour;

                EditorUtility.SetDirty(crossroad);
            }
        }

        private static void RemoveAllCrossroads()
        {
            var crossroads = FindObjectsByType<Crossroad>(FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None);
            foreach (var crossroad in crossroads)
            {
                if (crossroad.gameObject.TryGetComponent<CrossroadRegistrar>(out var registrar))
                    DestroyImmediate(registrar);

                if (crossroad.gameObject.TryGetComponent<EntityBehaviour>(out var entityBehaviour))
                    DestroyImmediate(entityBehaviour);

                if (crossroad.gameObject.TryGetComponent<SelfInitializedEntityView>(out var selfInitializer))
                    DestroyImmediate(selfInitializer);

                if (crossroad.gameObject.TryGetComponent<TransformRegistrar>(out var transformRegistrar))
                    DestroyImmediate(transformRegistrar);

                DestroyImmediate(crossroad);
            }
        }

        private static void ConnectRoadsToSplineComputers()
        {
            RemoveAllRoads();
            var crossroads = FindObjectsByType<Crossroad>(FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None);
            foreach (var crossroad in crossroads)
            {
                var splineConnections = crossroad.Node.GetConnections();
                foreach (var connection in splineConnections)
                {
                    var thisNodeIndex = connection.pointIndex;
                    SplineComputer spline = connection.spline;
                    Dictionary<int, Node> splineNodes = spline.GetNodes();
                    Node nextNode = null;
                    Node prevNode = null;

                    var sortedNodeIndices = splineNodes.Keys.OrderBy(x => x).ToList();
                    var currentNodePosition = sortedNodeIndices.IndexOf(thisNodeIndex);

                    if (currentNodePosition == sortedNodeIndices.Count - 1)
                    {
                        if (currentNodePosition > 0)
                        {
                            var prevNodeIndex = sortedNodeIndices[currentNodePosition - 1];
                            prevNode = splineNodes[prevNodeIndex];
                        }
                    }
                    else if (currentNodePosition == 0)
                    {
                        if (sortedNodeIndices.Count > 1)
                        {
                            var nextNodeIndex = sortedNodeIndices[1];
                            nextNode = splineNodes[nextNodeIndex];
                        }
                    }
                    else
                    {
                        var prevNodeIndex = sortedNodeIndices[currentNodePosition - 1];
                        var nextNodeIndex = sortedNodeIndices[currentNodePosition + 1];

                        prevNode = splineNodes[prevNodeIndex];
                        nextNode = splineNodes[nextNodeIndex];
                    }

                    var currentCrossroad = crossroad;

                    if (nextNode != null && nextNode.TryGetComponent<Crossroad>(out Crossroad crossroadNext))
                    {
                        var nextNodeIndex = sortedNodeIndices.FirstOrDefault(idx => splineNodes[idx] == nextNode);
                        double currentPercent = spline.GetPointPercent(thisNodeIndex);
                        double nextPercent = spline.GetPointPercent(nextNodeIndex);
                        var distance = spline.CalculateLength(currentPercent, nextPercent);
                        AddRoadComponent(spline, currentCrossroad, crossroadNext, distance, currentPercent, nextPercent);
                    }

                    if (prevNode != null && prevNode.TryGetComponent<Crossroad>(out Crossroad crossroadPrev))
                    {
                        var prevNodeIndex = sortedNodeIndices.FirstOrDefault(idx => splineNodes[idx] == prevNode);
                        double currentPercent = spline.GetPointPercent(thisNodeIndex);
                        double prevPercent = spline.GetPointPercent(prevNodeIndex);
                        var distance = spline.CalculateLength(currentPercent, prevPercent);
                        AddRoadComponent(spline, currentCrossroad, crossroadPrev, distance, currentPercent, prevPercent);
                    }
                }
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        private static void AddRoadComponent(SplineComputer spline,
            Crossroad currentCrossroad,
            Crossroad crossroadNext,
            float distance,
            double currentPercent,
            double nextPercent)
        {
            var road = spline.gameObject.AddComponent<Road>();
            road.Spline = spline;
            road.From = currentCrossroad.Id;
            road.To = crossroadNext.Id;
            road.Weight = distance;
            road.Id = $"{road.From}-{road.To}";
            road.StartPercentage = currentPercent;
            road.EndPercentage = nextPercent;

            var holder = GameObject.Find(RoadRegistrarsHolderName);
            if (holder == null)
            {
                holder = new GameObject(RoadRegistrarsHolderName);
            }
            
            var registrarGO = new GameObject($"RoadRegistrar({road.Id})");
            registrarGO.transform.parent = holder.transform;
            
            var registrar = registrarGO.gameObject.AddComponent<RoadRegistrar>();
            var selfInitializer = registrarGO.gameObject.AddComponent<SelfInitializedEntityView>();
            var entityBehaviour = registrarGO.gameObject.AddComponent<EntityBehaviour>();
            selfInitializer.EntityBehaviour = entityBehaviour;
            registrar.EntityView = entityBehaviour;
            registrar.m_Road = road;
            EditorUtility.SetDirty(road);
        }

        private static void RenameAllRoads()
        {
            var roads = FindObjectsByType<Road>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var road in roads)
            {
                road.name = $"E";
            }

            foreach (var road in roads)
            {
                road.name += $"({road.Id})";
            }
        }

        private static void RemoveAllRoads()
        {
            var roads = FindObjectsByType<Road>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var road in roads)
            {
                if(road.TryGetComponent(out RoadRegistrar registrar))
                    DestroyImmediate(registrar);
                
                if(road.TryGetComponent(out SelfInitializedEntityView selfInitializer))
                    DestroyImmediate(selfInitializer);
                
                if(road.TryGetComponent(out EntityBehaviour entityBehaviour))
                    DestroyImmediate(entityBehaviour);
                
                DestroyImmediate(road);
            }
            
            var roadRegistrars = FindObjectsByType<RoadRegistrar>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var roadRegistrar in roadRegistrars)
            {
                if(roadRegistrar.TryGetComponent(out RoadRegistrar registrar))
                    DestroyImmediate(registrar);
                
                if(roadRegistrar.TryGetComponent(out SelfInitializedEntityView selfInitializer))
                    DestroyImmediate(selfInitializer);
                
                if(roadRegistrar.TryGetComponent(out EntityBehaviour entityBehaviour))
                    DestroyImmediate(entityBehaviour);
                
                DestroyImmediate(roadRegistrar.gameObject);
            }
        }
    }
}
#endif