#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using Core.Roads.Behaviours;
using Dreamteck.Splines;
using GameFiles.Code.Common.Entity;
using GameFiles.Code.Common.Extensions;
using Sirenix.OdinInspector;
using TMPro.EditorUtilities;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Core.Pathfinding.Behaviours
{
    public class TestScript : MonoBehaviour
    {
        private List<GameEntity> _crews = new List<GameEntity>(); 
        
        private void Awake()
        {
            var m_roads = FindObjectsOfType<Road>();
            InitializeRandomCrew(m_roads, "Alpha");
            InitializeRandomCrew(m_roads, "Bravo");
            InitializeRandomCrew(m_roads, "Charlie");
            
        }

        private void InitializeRandomCrew(Road[] m_roads, string radioCode)
        {
            var randomRoad = m_roads.PickRandom();
            var randomWeight = Random.Range(0f, 1f) * randomRoad.Weight;
            GameEntity crew = CreateGameEntity.Crew(radioCode).AddGraphEdgeID(randomRoad.Id).AddGraphEdgeWeight(randomWeight);
            _crews.Add(crew);
            
            CreateGameEntity.CreateCrewVisualRequest(crew.CrewGUID, crew.GraphEdgeID, crew.GraphEdgeWeight);
            CreateGameEntity.CreateCrewDestinationPointRequest(crew.RoadMoverId);
            CreateGameEntity.CreatePathViewRequest(crew.RoadMoverId);
        }
        
        
        [System.Serializable]
        public class SplineSection
        {
            public SplineComputer spline;
            [Range(0f, 1f)] public float from = 0f;
            [Range(0f, 1f)] public float to = 1f;
            [Range(2, 100)] public int samples = 10;
        }

        [Header("Path sections")]
        public List<SplineSection> sections = new List<SplineSection>();

        [Header("Merged spline for visuals")]
        public SplineComputer mergedSpline;

        [Button]
        public void Merge()
        {
            if (mergedSpline == null || sections.Count == 0) return;

            List<SplinePoint> mergedPoints = new List<SplinePoint>();

            for (int i = 0; i < sections.Count; i++)
            {
                var sec = sections[i];
                if (sec.spline == null) continue;

                // take points from "from" to "to" with the specified number of samples
                for (int s = 0; s < sec.samples; s++)
                {
                    float t = Mathf.Lerp(sec.from, sec.to, s / (float)(sec.samples - 1));

                    SplineSample sample = sec.spline.Evaluate(t);

                    SplinePoint p = new SplinePoint(sample.position, sample.forward);
                    mergedPoints.Add(p);
                }

                // remove the duplicate point at the junction
                if (i > 0 && mergedPoints.Count > 0)
                {
                    mergedPoints.RemoveAt(mergedPoints.Count - sec.samples);
                }
            }

            mergedSpline.SetPoints(mergedPoints.ToArray());
        }
    }
}
#endif