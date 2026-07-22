using System.Collections.Generic;
using System.Linq;
using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Reverse
{
    /// <summary>
    /// View for Snake Reverse: renders segments with smooth linear interpolation
    /// between consecutive tick positions. The snake's logical state advances
    /// discretely (tick-based); only presentation is interpolated.
    /// On reverse, segments snap to their new positions without tweening.
    /// </summary>
    public class SnakeView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject segmentPrefab;

        [SerializeField]
        private Transform segmentParent;

        [SerializeField]
        private TickClock tickClock;

        [Header("Gradient")]
        [SerializeField]
        private Color headColor = Color.white;

        [SerializeField]
        private Color tailColor = Color.gray;

        // Cached renderer references parallel to segments, populated in EnsureSegmentCount.
        // Avoids repeated GetComponentChildren reflective lookups in RefreshGradient.
        private readonly List<Renderer> _segmentRenderers = new();

        private MaterialPropertyBlock _propertyBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private readonly List<GameObject> _segments = new();

        // Cached logical positions from the previous and current tick.
        // Updated in event handlers; read every frame for interpolation.
        private List<Vector2Int> _prevCells = new();
        private List<Vector2Int> _currentCells = new();

        private SnakeBody _snake;

        public void Initialize(SnakeBody snake)
        {
            if (tickClock == null)
            {
                Debug.LogError("[SnakeView] tickClock not assigned in Inspector.");
                enabled = false;
                return;
            }

            if (segmentPrefab == null)
            {
                Debug.LogError("[SnakeView] segmentPrefab not assigned in Inspector.");
                enabled = false;
                return;
            }

            _snake = snake;
            _snake.OnAdvanced += HandleAdvanced;
            _snake.OnReversed += HandleReversed;

            // Initial snapshot: prev == current so the snake stays still visually
            // until the first tick fires.
            _currentCells = _snake.Cells.ToList();
            _prevCells = new List<Vector2Int>(_currentCells);

            EnsureSegmentCount(_currentCells.Count);
            SnapToCurrent();

            _propertyBlock = new MaterialPropertyBlock();
            RefreshGradient();
        }

        private void Update()
        {
            if (tickClock == null || _currentCells.Count == 0) return;

            var t = tickClock.Progress;
            for (var i = 0; i < _currentCells.Count; i++)
            {
                var from = Grid2D.CellToWorld(_prevCells[i], Grid2D.SnakeElevation);
                var to = Grid2D.CellToWorld(_currentCells[i], Grid2D.SnakeElevation);
                _segments[i].transform.position = Vector3.Lerp(from, to, t);
            }
        }

        private void OnDestroy()
        {
            if (_snake == null) return;
            _snake.OnAdvanced -= HandleAdvanced;
            _snake.OnReversed -= HandleReversed;
        }

        private void HandleAdvanced()
        {
            // Shift: previous tick's positions become "prev", new state becomes "current".
            _prevCells = _currentCells;
            _currentCells = _snake.Cells.ToList();
        }

        private void HandleReversed()
        {
            // Reverse is a discontinuous event: all segments teleport to new positions.
            // We skip interpolation by setting prev = current so the next Update
            // renders the snake statically at its new state until the next tick.
            _currentCells = _snake.Cells.ToList();
            _prevCells = new List<Vector2Int>(_currentCells);

            EnsureSegmentCount(_currentCells.Count);
            RefreshGradient();
        }

        private void EnsureSegmentCount(int count)
        {
            while (_segments.Count < count)
            {
                var newSegment = Instantiate(segmentPrefab, segmentParent);
                _segments.Add(newSegment);

                // Cache the renderer at creation time so RefreshGradient can apply
                // colors without repeated GetComponentChildren lookups.
                var renderer = newSegment.GetComponentInChildren<Renderer>();
                _segmentRenderers.Add(renderer);
            }
        }

        private void SnapToCurrent()
        {
            for (var i = 0; i < _currentCells.Count; i++)
                _segments[i].transform.position = Grid2D.CellToWorld(_currentCells[i], Grid2D.SnakeElevation);
        }

        /// <summary>
        /// Recomputes per-segment color along the gradient from head to tail.
        /// To be called whenever the segment or the head/tail identity changes.
        /// </summary>
        private void RefreshGradient()
        {
            var count = _segments.Count;
            if (count == 0) return;

            for (var i = 0; i < count; i++)
            {
                // t=0 at head, t=1 at tail.
                var t = count > 1 ? (float)i / (count - 1) : 0f;
                var color = Color.Lerp(headColor, tailColor, t);

                var renderer = _segmentRenderers[i];
                if (renderer == null) continue;

                renderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(BaseColorId, color);
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }
    }
}