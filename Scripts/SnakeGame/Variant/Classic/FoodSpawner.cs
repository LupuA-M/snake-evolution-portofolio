using System;
using System.Collections.Generic;
using System.Linq;
using SnakeGame.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SnakeGame.Variant.Classic
{
    public class FoodSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameField gameField;

        [SerializeField]
        private GameObject foodPrefab;

        private readonly Dictionary<Vector2Int, GameObject> _foods = new();

        public IReadOnlyCollection<Vector2Int> CurrentFoodPositions => _foods.Keys;

        private SnakeBody _snake;

        public event Action OnGridFull;

        public void Initialize(SnakeBody snake)
        {
            _snake = snake;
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
        /// <param name="position"></param>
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

        private void SpawnOne()
        {
            var occupied = new HashSet<Vector2Int>(_snake.Cells);
            foreach (var pos in _foods.Keys) occupied.Add(pos);

            var freeCells = gameField.Space.AllCells.Where(c => !occupied.Contains(c)).ToList();
            if (freeCells.Count == 0)
            {
                OnGridFull?.Invoke();
                return;
            }

            var chosenCell = freeCells[Random.Range(0, freeCells.Count)];
            var go = Instantiate(foodPrefab, Grid2D.CellToWorld(chosenCell, Grid2D.SnakeElevation),
                Quaternion.identity);
            _foods[chosenCell] = go;
        }
    }
}