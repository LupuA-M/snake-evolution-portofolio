using System.Collections.Generic;
using System.Linq;
using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Classic
{
    public class GrowRule : IEatingRule
    {
        public Vector2Int? ApplyTick(SnakeBody snake, IReadOnlyCollection<Vector2Int> foodPositions)
        {
            var nextHead = snake.PeekNextHead();
            if (foodPositions.Contains(nextHead))
            {
                snake.Grow();
                return nextHead;
            }

            snake.Advance();
            return null;
        }
    }
}