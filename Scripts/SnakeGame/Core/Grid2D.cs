using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Core
{
    public class Grid2D
    {
        public int Width { get; }
        public int Height { get; }

        public const float SnakeElevation = 1.01f;
        public const float GameFieldElevation = 0f;

        public Grid2D(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public bool IsInBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
        }

        public bool IsInBoundsPlusBorder(Vector2Int cell)
        {
            return cell.x >= -1 && cell.x < Width + 1 && cell.y >= -1 && cell.y < Height + 1;
        }

        public IEnumerable<Vector2Int> AllCells
        {
            get
            {
                for (var x = 0; x < Width; x++)
                for (var y = 0; y < Height; y++)
                    yield return new Vector2Int(x, y);
            }
        }

        public static Vector3 CellToWorld(Vector2Int cell, float y)
        {
            return new Vector3(cell.x, y, cell.y);
        }
    }
}