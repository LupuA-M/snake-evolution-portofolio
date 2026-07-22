using System;
using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Core
{
    public class SnakeBody
    {
        private readonly LinkedList<Vector2Int> _cells; // List of the snake's body segment positions
        private Vector2Int _currentDirection;
        private Vector2Int _pendingDirection;

        public Vector2Int Head => _cells.First.Value;
        public Vector2Int CurrentDirection => _currentDirection;
        public IReadOnlyCollection<Vector2Int> Cells => _cells;
        public bool IsAlive { get; private set; }

        // Events
        public event Action OnAdvanced;
        public event Action OnGrew;
        public event Action OnDied;
        public event Action OnReversed;

        public SnakeBody(Vector2Int startHead, Vector2Int startDirection, int initialLength)
        {
            _cells = new LinkedList<Vector2Int>();
            for (var i = 0; i < initialLength; i++) _cells.AddLast(startHead - i * startDirection);

            _currentDirection = startDirection;
            _pendingDirection = startDirection;
            IsAlive = true;
        }

        public void TrySetPendingDirection(Vector2Int direction)
        {
            if (direction != -_currentDirection) _pendingDirection = direction;
        }

        public void Advance()
        {
            var newHead = CommitDirectionAndComputeHead();
            foreach (var cell in _cells)
                if (cell != _cells.Last.Value && newHead == cell)
                {
                    Kill();
                    return;
                }

            _cells.AddFirst(newHead);
            _cells.RemoveLast();
            OnAdvanced?.Invoke();
        }

        public void Grow()
        {
            var newHead = CommitDirectionAndComputeHead();
            _cells.AddFirst(newHead);
            OnGrew?.Invoke();
        }

        /// <summary>
        /// Grows the snake by one cell and then reverses the entire body.
        /// The movement direction is recalculated from geometry and the pending input is reset
        /// so that the input from before the reverse does not apply on the next tick.
        /// </summary>
        public void ReverseAndGrow()
        {
            var newHead = CommitDirectionAndComputeHead();
            _cells.AddFirst(newHead);

            // LinkedList<T> has no built-in Reverse(), so we copy through a Stack
            // (LIFO order) to obtain the reversed sequence, then rebuild _cells.
            var reversed = new Stack<Vector2Int>(_cells);
            _cells.Clear();
            foreach (var cell in reversed) _cells.AddLast(cell);

            _currentDirection = _cells.First.Value - _cells.First.Next.Value;
            _pendingDirection = _currentDirection;

            OnReversed?.Invoke();
        }

        public void Kill()
        {
            IsAlive = false;
            OnDied?.Invoke();
        }

        private Vector2Int CommitDirectionAndComputeHead()
        {
            _currentDirection = _pendingDirection;
            return _cells.First.Value + _currentDirection;
        }

        public Vector2Int PeekNextHead()
        {
            return _cells.First.Value + _pendingDirection;
        }
    }
}