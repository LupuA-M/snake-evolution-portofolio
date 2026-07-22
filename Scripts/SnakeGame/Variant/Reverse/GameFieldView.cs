using UnityEngine;
using SnakeGame.Core;

namespace SnakeGame.Variant.Reverse
{
    public class GameFieldView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject lightCellPrefab;

        [SerializeField]
        private GameObject darkCellPrefab;

        [SerializeField]
        private Transform cellParent;

        public void Initialize(Grid2D grid)
        {
            if (lightCellPrefab == null || darkCellPrefab == null)
            {
                Debug.LogError("[GameFieldView] cell prefabs not assigned in Inspector.");
                enabled = false;
                return;
            }

            foreach (var cell in grid.AllCells)
            {
                var prefab = (cell.x + cell.y) % 2 == 0 ? lightCellPrefab : darkCellPrefab;
                var instance = Instantiate(prefab, cellParent);
                instance.transform.position = Grid2D.CellToWorld(cell, Grid2D.GameFieldElevation);
            }
        }
    }
}