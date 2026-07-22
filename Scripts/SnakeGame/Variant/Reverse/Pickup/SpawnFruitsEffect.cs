using UnityEngine;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// On apply, spawns a configured number of additional foods on random free cells.
    /// Free cells are computed at apply time, excluding the snake's body and existing foods.
    /// </summary>
    public class SpawnFruitsEffect : IPickupEffect
    {
        private readonly FoodSpawner _foodSpawner;
        private readonly GridOccupancyTracker _occupancyTracker;
        private readonly int _count;

        public SpawnFruitsEffect(FoodSpawner foodSpawner, GridOccupancyTracker occupancyTracker, int count)
        {
            _foodSpawner = foodSpawner;
            _occupancyTracker = occupancyTracker;
            _count = count;
        }

        public void Apply()
        {
            var freeCells = _occupancyTracker.GetFreeCells();
            var toSpawn = Mathf.Min(_count, freeCells.Count);

            for (var i = 0; i < toSpawn; i++)
            {
                var index = Random.Range(0, freeCells.Count);
                var chosenCell = freeCells[index];
                _foodSpawner.SpawnAt(chosenCell);
                freeCells.RemoveAt(index);
            }
        }
    }
}