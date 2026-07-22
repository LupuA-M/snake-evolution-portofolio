using UnityEngine;

namespace SnakeGame.Core
{
    public static class Directions
    {
        public static readonly Vector2Int Up = new(0, 1);
        public static readonly Vector2Int Down = new(0, -1);
        public static readonly Vector2Int Left = new(-1, 0);
        public static readonly Vector2Int Right = new(1, 0);
    }
}