using UnityEngine;

namespace Player.HubSpecific
{
    /// <summary>
    /// A single recorded point on the snake's trail.
    /// Stores both position and rotation so followers can orient themselves
    /// along the path direction.
    /// </summary>
    public struct TrailPoint
    {
        public Vector3 Position;
        public Quaternion Rotation;

        public TrailPoint(Vector3 position, Quaternion rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }
}