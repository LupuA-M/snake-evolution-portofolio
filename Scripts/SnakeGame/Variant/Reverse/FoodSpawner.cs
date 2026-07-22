using System;
using System.Collections.Generic;
using SnakeGame.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SnakeGame.Variant.Reverse
{
    public class FoodSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject foodPrefab;

        private readonly Dictionary<Vector2Int, GameObject> _foods = new();

        public IReadOnlyCollection<Vector2Int> CurrentFoodPositions => _foods.Keys;

        private GridOccupancyTracker _occupancyTracker;

        public event Action OnGridFull;

        public void Initialize(GridOccupancyTracker occupancyTracker)
        {
            _occupancyTracker = occupancyTracker;
        }

        /// <summary>
        /// Ensures at least one food exists on the grid.
        /// Raises OnGridFull if no free cell exists.
        /// </summary>
        public void EnsureMinimumFood()
        {
            if (_foods.Count > 0) return;
            SpawnOne();
        }

        /// <summary>
        /// Removes the food at the given position, if any. Used by the controller
        /// when the eating rule reports a consumed position.
        /// </summary>
        public void ConsumeAt(Vector2Int position)
        {
            if (!_foods.TryGetValue(position, out var go)) return;
            Destroy(go);
            _foods.Remove(position);
        }

        /// <summary>
        /// Despawns all foods. Called on player death.
        /// </summary>
        public void DespawnAll()
        {
            foreach (var go in _foods.Values) Destroy(go);
            _foods.Clear();
        }

        /// <summary>
        /// Spawns a food item at the given cell. Assumes the cell is free.
        /// </summary>
        /// <param name="cell"></param>
        public void SpawnAt(Vector2Int cell)
        {
            if (_foods.ContainsKey(cell)) return;

            var go = Instantiate(foodPrefab, Grid2D.CellToWorld(cell, Grid2D.SnakeElevation), Quaternion.identity);
            _foods[cell] = go;
        }

        private void SpawnOne()
        {
            var freeCells = _occupancyTracker.GetFreeCells();
            if (freeCells.Count == 0)
            {
                OnGridFull?.Invoke();
                return;
            }

            var chosenCell = freeCells[Random.Range(0, freeCells.Count)];
            SpawnAt(chosenCell);
        }
    }
}