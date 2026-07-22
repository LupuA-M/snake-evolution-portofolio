using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SnakeGame.Core;
using SnakeGame.Variant.Reverse.Pickup;

namespace SnakeGame.Variant.Reverse
{
    /// <summary>
    /// Single source of truth for grid occupancy in Snake Reverse.
    /// Aggregates positions of the snake body, all foods and all pickups.
    /// Queried by spawners and pickup effects to compute free cells constantly. 
    /// </summary>
    public class GridOccupancyTracker
    {
        private readonly Grid2D _space;
        private readonly SnakeBody _snake;
        private readonly FoodSpawner _foodSpawner;
        private readonly IReadOnlyList<PickupSpawner> _pickupSpawners;

        public GridOccupancyTracker(
            Grid2D space,
            SnakeBody snake,
            FoodSpawner spawner,
            IReadOnlyList<PickupSpawner> pickupSpawners)
        {
            _space = space;
            _snake = snake;
            _foodSpawner = spawner;
            _pickupSpawners = pickupSpawners;
        }

        /// <summary>
        /// Returns a fresh list containing all the unoccupied cells. 
        /// </summary>
        public List<Vector2Int> GetFreeCells()
        {
            var occupied = new HashSet<Vector2Int>(_snake.Cells);

            foreach (var pos in _foodSpawner.CurrentFoodPositions)
                occupied.Add(pos);

            foreach (var spawner in _pickupSpawners)
                if (spawner.CurrentPickupPosition.HasValue)
                    occupied.Add(spawner.CurrentPickupPosition.Value);

            return _space.AllCells.Where(c => !occupied.Contains(c)).ToList();
        }
    }
}