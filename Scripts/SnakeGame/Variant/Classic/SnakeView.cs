using System.Collections.Generic;
using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Classic
{
    public class SnakeView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject segmentPrefab;

        [SerializeField]
        private Transform segmentParent;

        private readonly List<GameObject> _segments = new();
        private SnakeBody _snake;


        public void Initialize(SnakeBody snake)
        {
            _snake = snake;
            _snake.OnAdvanced += HandleAdvanced;
            _snake.OnGrew += HandleGrew;

            Sync();
        }

        private void OnDestroy()
        {
            if (_snake == null) return;
            _snake.OnAdvanced -= HandleAdvanced;
            _snake.OnGrew -= HandleGrew;
        }

        private void HandleAdvanced()
        {
            Sync();
        }

        private void HandleGrew()
        {
            Sync();
        }

        private void Sync()
        {
            while (_segments.Count < _snake.Cells.Count)
            {
                var newSegment = Instantiate(segmentPrefab, segmentParent);
                _segments.Add(newSegment);
            }

            var i = 0;
            foreach (var cell in _snake.Cells)
            {
                _segments[i].transform.position = Grid2D.CellToWorld(cell, Grid2D.SnakeElevation);
                i++;
            }
        }
    }
}