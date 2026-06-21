using System.Collections.Generic;
using System.Linq;
using Core.Pathfinding.Pathfinding;
using Dreamteck.Splines;
using R3;
using UnityEngine;
using VContainer;

namespace Core.Pathfinding.Behaviours
{
    public class PathView : MonoBehaviour
    {
        public ReactiveProperty<bool> IsActive = new ReactiveProperty<bool>(false);
        [SerializeField] private SplineComputer m_spline;
        [SerializeField] private SplineUser m_splineUser;
        [SerializeField] private float m_precision;

        private List<SplineSection> _sections = new List<SplineSection>();
        private GameContext _game;
        private float _buildLength;
        private float _minDistance = 0.01f;

        [Inject]
        private void Construct(GameContext game)
        {
            _game = game;
        }

        private void Awake()
        {
            IsActive
                .Subscribe(SetActive)
                .AddTo(this);
        }

        public void BuildPath(List<PathSegment> segments)
        {
            var _roads = _game.GetGroup(GameMatcher.AllOf(GameMatcher.RoadView));//TODO Dangerous road finding
            _sections.Clear();
            _buildLength = 0f;
            foreach (var segment in segments)
            {
                _buildLength += segment.Distance;

                foreach (var road in _roads)
                {
                    if (road.RoadView.Id == segment.EdgeId)
                    {
                        _sections.Add(new SplineSection
                        {
                            spline = road.RoadView.Spline,
                            from = road.RoadView.LengthToPercent(segment.StartWeight),
                            to = road.RoadView.LengthToPercent(segment.EndWeight),
                            samples = (int) Mathf.Max(2, segment.Distance / m_precision)
                        });
                    }
                }
            }

            if (_buildLength <= _minDistance)
            {
                return;
            }

            Merge();
        }

        public void UpdatePath(List<PathSegment> segments)
        {
            var currentLength = 0f;
            foreach (var segment in segments)
            {
                currentLength += segment.Distance;
            }

            float percent = 1f;
            if (_buildLength > 0)
            {
                percent = 1 - (currentLength / _buildLength);
            }

            m_splineUser.SetClipRange(percent, 1);
        }

        private void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        private void Merge()
        {
            if (m_spline == null || _sections.Count == 0) return;

            List<SplinePoint> mergedPoints = new List<SplinePoint>();

            for (int i = 0; i < _sections.Count; i++)
            {
                var sec = _sections[i];
                if (sec.spline == null) continue;

                for (int s = 0; s < sec.samples; s++)
                {
                    float t = Mathf.Lerp(sec.from, sec.to, s / (float) (sec.samples - 1));
                    SplineSample sample = sec.spline.Evaluate(t);
                    SplinePoint p = new SplinePoint(sample.position, sample.forward);
                    mergedPoints.Add(p);
                }
            }

            var updatedPoints = RemoveCloseConsecutivePoints(mergedPoints, 0.01f);

            m_spline.SetPoints(updatedPoints.ToArray());
        }

        private List<SplinePoint> RemoveCloseConsecutivePoints(List<SplinePoint> points, float minDistance)
        {
            if (points.Count <= 1) return points;

            List<SplinePoint> filteredPoints = new List<SplinePoint>();
            filteredPoints.Add(points[0]);

            for (int i = 1; i < points.Count; i++)
            {
                Vector3 currentPos = points[i].position;
                Vector3 lastAddedPos = filteredPoints[filteredPoints.Count - 1].position;

                float distance = Vector3.Distance(currentPos, lastAddedPos);

                if (distance >= minDistance)
                {
                    filteredPoints.Add(points[i]);
                }
            }

            return filteredPoints;
        }

        private class SplineSection
        {
            public SplineComputer spline;
            [Range(0f, 1f)] public float from = 0f;
            [Range(0f, 1f)] public float to = 1f;
            [Range(2, 100)] public int samples = 20;
        }
    }
}