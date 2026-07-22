using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Reverse
{
    public class KeyboardDirectionProvider : MonoBehaviour
    {
        private Vector2Int _requestedDirection;
        private bool _inverted;

        public Vector2Int RequestedDirection => _requestedDirection;

        public void Initialize(Vector2Int initialDirection)
        {
            _requestedDirection = initialDirection;
        }

        private void Update()
        {
            Vector2Int? newInput = null;

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                newInput = Directions.Up;

            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                newInput = Directions.Right;

            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                newInput = Directions.Down;

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                newInput = Directions.Left;

            if (newInput.HasValue)
                _requestedDirection = _inverted ? -newInput.Value : newInput.Value;
        }

        public void SetInverted(bool inverted)
        {
            _inverted = inverted;
        }
    }
}