using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Core
{
    public interface IEatingRule
    {
        /// <summary>
        /// Decides what happens this tick based on whether the snake's next head
        /// would land on food. Applies the effect (Advance/Grow/etc...) on the snake. 
        /// </summary>
        /// <returns>The position of the consumed food, or null if none was eaten.</returns>
        Vector2Int? ApplyTick(SnakeBody snake, IReadOnlyCollection<Vector2Int> foodPosition);
    }
}