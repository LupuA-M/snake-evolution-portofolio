using UnityEngine;

namespace SnakeGame.Core
{
    public class Food
    {
        public Vector2Int Position { get; }

        public Food(Vector2Int coordinates)
        {
            Position = coordinates;
        }
    }
}