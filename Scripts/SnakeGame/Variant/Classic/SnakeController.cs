using System;
using UnityEngine;
using SnakeGame.Core;

namespace SnakeGame.Variant.Classic
{
    public class SnakeController : MonoBehaviour, ISnakeGameplay
    {
        [Header("References")]
        [SerializeField]
        private GameField gameField;

        [SerializeField]
        private TickClock tickClock;

        [SerializeField]
        private KeyboardDirectionProvider directionProvider;

        [SerializeField]
        private SnakeView snakeView;

        [SerializeField]
        private FoodSpawner foodSpawner;

        [Header("Initial State")]
        [SerializeField]
        private Vector2Int startPosition = new(7, 8);

        [SerializeField]
        private Vector2Int startDirection = Directions.Right;

        [SerializeField]
        private int startLength = 3;

        private IEatingRule _eatingRule;

        private SnakeBody _snake;

        // Events
        public event Action OnFoodEaten;
        public event Action OnPlayerDied;
        public event Action OnGridFull;
        public event Action OnPlayerMoved;

        private void Start()
        {
            if (gameField == null || tickClock == null || directionProvider == null
                || snakeView == null || foodSpawner == null)
            {
                Debug.LogError("[SnakeController] One or more serialized references not assigned.");
                enabled = false;
                return;
            }

            _snake = new SnakeBody(startPosition, startDirection, startLength);
            _eatingRule = new GrowRule();


            directionProvider.Initialize(startDirection);
            foodSpawner.Initialize(_snake);
            snakeView.Initialize(_snake);

            tickClock.OnTick += HandleTick;
            _snake.OnDied += HandleDeath;
            _snake.OnAdvanced += HandlePlayerMoved;
            foodSpawner.OnGridFull += HandleGridFull;

            foodSpawner.EnsureMinimumFood();
        }

        private void OnDestroy()
        {
            if (tickClock != null) tickClock.OnTick -= HandleTick;
            if (_snake != null) _snake.OnDied -= HandleDeath;
            if (foodSpawner != null) foodSpawner.OnGridFull -= HandleGridFull;
            if (_snake != null) _snake.OnAdvanced -= HandlePlayerMoved;
        }

        private void HandleTick()
        {
            _snake.TrySetPendingDirection(directionProvider.RequestedDirection);
            var eatenPosition = _eatingRule.ApplyTick(_snake, foodSpawner.CurrentFoodPositions);

            if (!_snake.IsAlive) return;
            if (!gameField.Space.IsInBounds(_snake.Head)) _snake.Kill();

            if (eatenPosition.HasValue && _snake.IsAlive)
            {
                OnFoodEaten?.Invoke();
                foodSpawner.ConsumeAt(eatenPosition.Value);
                foodSpawner.EnsureMinimumFood();
            }
        }

        private void HandleDeath()
        {
            OnPlayerDied?.Invoke();
            foodSpawner.DespawnAll();
        }

        private void HandleGridFull()
        {
            OnGridFull?.Invoke();
        }

        private void HandlePlayerMoved()
        {
            OnPlayerMoved?.Invoke();
        }
    }
}