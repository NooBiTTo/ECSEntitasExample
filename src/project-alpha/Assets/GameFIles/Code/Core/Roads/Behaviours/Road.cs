using System;
using Core.Pathfinding.Pathfinding;
using Dreamteck.Splines;
using Sirenix.OdinInspector;
using Unity.Mathematics;
using UnityEngine;

namespace Core.Roads.Behaviours
{
    public class Road : MonoBehaviour, IGraphEdge
    {
        [SerializeField] private SplineComputer m_spline;
        [SerializeField] private double m_startPercentage;
        [SerializeField] private double m_endPercentage;

        [SerializeField] private string m_from;
        [SerializeField] private string m_to;
        [SerializeField] private float m_weight;
        [SerializeField] private string m_id;
        private float _length;

        public SplineComputer Spline
        {
            get => m_spline;
            set => m_spline = value;
        }

        public double StartPercentage
        {
            get => m_startPercentage;
            set => m_startPercentage = value;
        }

        public double EndPercentage
        {
            get => m_endPercentage;
            set => m_endPercentage = value;
        }

        public string From
        {
            get => m_from;
            set => m_from = value;
        }

        public string To
        {
            get => m_to;
            set => m_to = value;
        }

        public float Weight
        {
            get => m_weight;
            set => m_weight = value;
        }

        public string Id
        {
            get => m_id;
            set => m_id = value;
        }

        public float Length
        {
            get
            {
                if (_length == 0)
                {
                    _length = Spline.CalculateLength(StartPercentage, EndPercentage);
                }

                return _length;
            }
        }
        
        private bool IsReverse => StartPercentage > EndPercentage;

        public RoadPointData GetPointOnSpline(float weight)
        {
            float distance = WeightToLength(weight);
            
            var direction = IsReverse ? Dreamteck.Splines.Spline.Direction.Backward : Dreamteck.Splines.Spline.Direction.Forward;
        
            double uniformPercent = Spline.Travel(StartPercentage, distance, direction);
            var result = Spline.Evaluate(uniformPercent);
            
            var data = new RoadPointData
            {
                Rotation = IsReverse ? result.rotation * Quaternion.Euler(0f, 180f, 0f) : result.rotation,
                Position = result.position,
                Distance = distance
            };
            return data;
        }

        public RoadPointData GetClosestPointOnSpline(Vector3 position)
        {
            var result = Spline.Project(position, StartPercentage, EndPercentage);
            float distance = ((float)(result.percent - StartPercentage) / (float)(EndPercentage - StartPercentage)) * Length;
            return new RoadPointData
            {
                Rotation = result.rotation,
                Position = result.position,
                Distance = distance
            };
        }
        
        public float WeightToLength(float weight)
        {
            return weight / Weight * Length;
        }
        
        public float LengthToWeight(float length)
        {
            return length / Length * Weight;
        }

        public float LengthToPercent(float length)
        {
            float result = 0;
            if (length >= Length)
            {
                return (float)EndPercentage;
            }

            if (length <= 0)
            {
                return (float)StartPercentage;           
            }
            
            if (IsReverse)
            {
                result = (float)(StartPercentage - (StartPercentage - EndPercentage) * (length / Length));
            }
            else
            {
                result = (float)(StartPercentage + (EndPercentage - StartPercentage) * (length / Length));
            }
            
            return result;
        }
    }
}