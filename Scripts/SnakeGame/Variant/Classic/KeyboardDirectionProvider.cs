using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Variant.Classic
{
    public class KeyboardDirectionProvider : MonoBehaviour
    {
        private Vector2Int _requestedDirection;

        public Vector2Int RequestedDirection => _requestedDirection;

        public void Initialize(Vector2Int initialDirection)
        {
            _requestedDirection = initialDirection;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                _requestedDirection = Directions.Up;

            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                _requestedDirection = Directions.Right;

            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                _requestedDirection = Directions.Down;

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                _requestedDirection = Directions.Left;
        }
    }
}