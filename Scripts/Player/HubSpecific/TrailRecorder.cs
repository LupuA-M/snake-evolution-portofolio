using System.Collections.Generic;
using UnityEngine;

namespace Player.HubSpecific
{
    public class TrailRecorder : MonoBehaviour
    {
        [Header("Recording")]
        [Tooltip("Distance the head must travel before a new point is recorded.")]
        [SerializeField]
        private float recordingInterval = 0.1f;

        [Tooltip("Maximum number of points kept in history. Older points are discarded.")]
        [SerializeField]
        private int maxPoints = 200;

        [Header("Debug")]
        [SerializeField]
        private bool drawGizmos = true;

        [SerializeField]
        private Color gizmoColor = Color.yellow;

        [SerializeField]
        private float gizmoRadius = 0.05f;

        private readonly List<TrailPoint> _points = new();
        private Vector3 _lastRecordedPosition;

        private void Start()
        {
            var startPos = transform.position;
            var startRot = transform.rotation;
            var backwardDirection = -transform.forward;
            // Seed the trail with the starting point so segments have something
            // to follow from frame one.
            _lastRecordedPosition = transform.position;

            // Pre-populate the trail with synthetic points behind the head.
            // This ensures that the body segments have something to follow at frame zero
            var seedPointCount = Mathf.CeilToInt(maxPoints * 0.1f); // 10% of capacity
            for (var i = seedPointCount; i >= 1; i--)
            {
                var syntheticPos = startPos + backwardDirection * (recordingInterval * i);
                _points.Add(new TrailPoint(syntheticPos, startRot));
            }

            _points.Add(new TrailPoint(transform.position, transform.rotation));
        }

        private void FixedUpdate()
        {
            var distanceMoved = Vector3.Distance(transform.position, _lastRecordedPosition);

            if (distanceMoved >= recordingInterval)
            {
                _points.Add(new TrailPoint(transform.position, transform.rotation));
                _lastRecordedPosition = transform.position;

                // Trim the oldest points if we exceed capacity
                if (_points.Count > maxPoints) _points.RemoveAt(0);
            }
        }

        /// <summary>
        /// Returns the trail point at the given distance behind the current head position,
        /// interpolated between recorded points for smooth movement.
        /// If not enough trail has been recorded yet, returns the oldest point available.
        /// </summary>
        /// <param name="distanceBehind"></param>
        /// <returns></returns>
        public TrailPoint GetPointAtDistance(float distanceBehind)
        {
            if (_points.Count == 0)
                // Fallback: no trail yet, return current position
                return new TrailPoint(transform.position, transform.rotation);

            // Walk backwards from the head accumulating distance, until we pass
            // the requested distance behind. Then interpolate between the two
            // points that bracket it.
            var currentPos = transform.position;
            var accumulated = 0f;

            // Start from the most recent recorded point
            for (var i = _points.Count - 1; i >= 0; i--)
            {
                var nextPos = _points[i].Position;
                var segmentLength = Vector3.Distance(currentPos, nextPos);

                if (accumulated + segmentLength >= distanceBehind)
                {
                    // The target distance falls within this segment.
                    // Interpolate between currentPos and nextPos.
                    var remaining = distanceBehind - accumulated;
                    var t = segmentLength > 0f ? remaining / segmentLength : 0f;

                    var interpolatedPos = Vector3.Lerp(currentPos, nextPos, t);

                    // For rotation, interpolate between the rotation we'd associate
                    // with current Pos (head's rotation) and the recorded point's rotation.
                    var currentRot = i == _points.Count - 1
                        ? transform.rotation
                        : _points[i + 1].Rotation;
                    var interpolatedRot = Quaternion.Slerp(currentRot, _points[i].Rotation, t);

                    return new TrailPoint(interpolatedPos, interpolatedRot);
                }

                accumulated += segmentLength;
                currentPos = nextPos;
            }

            // Not enough trail recorded yed - return the oldest point we have.
            return _points[0];
        }

        private void OnDrawGizmos()
        {
            if (!drawGizmos || _points == null) return;

            Gizmos.color = gizmoColor;
            foreach (var point in _points) Gizmos.DrawSphere(point.Position, gizmoRadius);
        }
    }
}