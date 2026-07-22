using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Classic
{
    public class GameFieldView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject cellPrefab;

        [SerializeField]
        private GameObject borderPrefab;

        [SerializeField]
        private Transform cellParent;

        public void Initialize(Grid2D grid)
        {
            for (var x = -2; x <= grid.Width + 1; x++)
            for (var y = -2; y <= grid.Height + 1; y++)
            {
                Vector2Int cell = new(x, y);
                if (!grid.IsInBoundsPlusBorder(cell))
                {
                    var outerRingBorder = Instantiate(cellPrefab, cellParent);
                    outerRingBorder.transform.position = Grid2D.CellToWorld(cell, Grid2D.GameFieldElevation);
                }
            }

            for (var x = -1; x <= grid.Width; x++)
            for (var y = -1; y <= grid.Height; y++)
            {
                Vector2Int cell = new(x, y);
                if (!grid.IsInBounds(cell))
                {
                    var innerRingBorder = Instantiate(borderPrefab, cellParent);
                    innerRingBorder.transform.position = Grid2D.CellToWorld(cell, Grid2D.GameFieldElevation);
                }
            }

            foreach (var cell in grid.AllCells)
            {
                var newCell = Instantiate(cellPrefab, cellParent);
                newCell.transform.position = Grid2D.CellToWorld(cell, Grid2D.GameFieldElevation);
            }
        }
    }
}