using System.Collections.Generic;
using System.Linq;
using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Reverse
{
    /// <summary>
    /// Eating rule for Snake Reverse: when the snake eats food, it grows by one
    /// cell and the entire body reverses. The former tail becomes the new head;
    /// the newly grown cell (food position) becomes the new tail.
    /// On a tick without food, behaves identically to GrowRule.
    /// </summary>
    public class ReverseAndGrowRule : IEatingRule
    {
        public Vector2Int? ApplyTick(SnakeBody snake, IReadOnlyCollection<Vector2Int> foodPositions)
        {
            var nextHead = snake.PeekNextHead();
            if (foodPositions.Contains(nextHead))
            {
                snake.ReverseAndGrow();
                return nextHead;
            }

            snake.Advance();
            return null;
        }
    }
}