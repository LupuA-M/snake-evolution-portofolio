using UnityEngine;

namespace Player.HubSpecific
{
    /// <summary>
    /// A single body segment that follows the snake's trail at a fixed distance
    /// behind the head. Reads positions from a TrailRecorder and updates it's own
    /// transform each time. 
    /// </summary>
    public class BodySegmentFollower : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The trail recorder to follow. Usually on the snake's head.")]
        [SerializeField]
        private TrailRecorder trailRecorder;

        [Header("Follow Settings")]
        [Tooltip("How far behind the head this segment follows, in world units.")]
        [SerializeField]
        private float followDistance = 0.6f;

        private void LateUpdate()
        {
            if (trailRecorder == null) return;

            var point = trailRecorder.GetPointAtDistance(followDistance);
            transform.position = point.Position;
            transform.rotation = point.Rotation;
        }
    }
}