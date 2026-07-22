using UnityEngine;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Logical representation of a pickup on the grid.
    /// Pairs a position with the effect that will be applied.
    /// </summary>
    public class Pickup
    {
        public Vector2Int Position { get; }
        public IPickupEffect Effect { get; }
        public float SpawnTime { get; }
        public float Lifetime { get; }

        public Pickup(Vector2Int position, IPickupEffect effect, float lifetime)
        {
            Position = position;
            Effect = effect;
            SpawnTime = Time.time;
            Lifetime = lifetime;
        }

        public float RemainingTime => Mathf.Max(0f, SpawnTime + Lifetime - Time.time);
        public bool IsExpired => Time.time >= SpawnTime + Lifetime;
    }
}