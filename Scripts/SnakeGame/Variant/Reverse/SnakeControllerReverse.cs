using System;
using System.Collections.Generic;
using UnityEngine;
using SnakeGame.Core;
using SnakeGame.Variant.Reverse.Pickup;
using Random = UnityEngine.Random;

namespace SnakeGame.Variant.Reverse
{
    public class SnakeControllerReverse : MonoBehaviour, ISnakeGameplay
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

        [SerializeField]
        private EffectManager effectManager;

        [Header("Pickup Spawners")]
        [SerializeField]
        private PickupSpawner foodBowlSpawner;

        [SerializeField]
        private PickupSpawner speedPotionSpawner;

        [SerializeField]
        private PickupSpawner slowPotionSpawner;

        [SerializeField]
        private PickupSpawner wineBottleSpawner;

        [Header("Initial State")]
        [SerializeField]
        private Vector2Int startPosition = new(7, 8);

        [SerializeField]
        private Vector2Int startDirection = Directions.Right;

        [SerializeField]
        private int startLength = 3;

        [Header("Speed Potion")]
        [SerializeField]
        private float speedPotionFactor = 0.5f;

        [SerializeField]
        private float speedPotionDuration = 5f;

        [Header("Slow Potion")]
        [SerializeField]
        private float slowPotionFactor = 1.8f;

        [SerializeField]
        private float slowPotionDuration = 5f;

        [Header("Wine Bottle")]
        [SerializeField]
        private float wineBottleDuration = 5f;

        private IEatingRule _eatingRule;
        private SnakeBody _snake;
        private GridOccupancyTracker _occupancyTracker;

        // Events
        public event Action OnFoodEaten;
        public event Action OnPlayerDied;
        public event Action OnGridFull;
        public event Action OnPlayerMoved;

        private void Start()
        {
            if (gameField == null || tickClock == null || directionProvider == null
                || snakeView == null || foodSpawner == null || speedPotionSpawner == null
                || slowPotionSpawner == null || effectManager == null || foodBowlSpawner == null
                || wineBottleSpawner == null)
            {
                Debug.LogError("[SnakeController] One or more serialized references not assigned.");
                enabled = false;
                return;
            }

            _snake = new SnakeBody(startPosition, startDirection, startLength);
            _eatingRule = new ReverseAndGrowRule();

            var pickupSpawners = new List<PickupSpawner>
            {
                foodBowlSpawner, speedPotionSpawner, slowPotionSpawner, wineBottleSpawner
            };
            _occupancyTracker = new GridOccupancyTracker(
                gameField.Space, _snake, foodSpawner, pickupSpawners);

            directionProvider.Initialize(startDirection);
            foodSpawner.Initialize(_occupancyTracker);
            foodBowlSpawner.Initialize(_occupancyTracker, CreateFoodBowlEffect);
            speedPotionSpawner.Initialize(_occupancyTracker, CreateSpeedPotionEffect);
            slowPotionSpawner.Initialize(_occupancyTracker, CreateSlowPotionEffect);
            wineBottleSpawner.Initialize(_occupancyTracker, CreateWineBottleEffect);
            snakeView.Initialize(_snake);

            tickClock.OnTick += HandleTick;
            _snake.OnDied += HandleDeath;
            _snake.OnAdvanced += HandlePlayerMoved;
            foodSpawner.OnGridFull += HandleGridFull;
            _snake.OnReversed += HandleReversed;

            foodSpawner.EnsureMinimumFood();
        }

        private void OnDestroy()
        {
            if (tickClock != null) tickClock.OnTick -= HandleTick;
            if (_snake != null) _snake.OnDied -= HandleDeath;
            if (foodSpawner != null) foodSpawner.OnGridFull -= HandleGridFull;
            if (_snake != null) _snake.OnAdvanced -= HandlePlayerMoved;
            if (_snake != null) _snake.OnReversed -= HandleReversed;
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

            if (_snake.IsAlive)
            {
                foodBowlSpawner.TryConsume(_snake.Head);
                speedPotionSpawner.TryConsume(_snake.Head);
                slowPotionSpawner.TryConsume(_snake.Head);
                wineBottleSpawner.TryConsume(_snake.Head);
            }
        }

        private void HandleDeath()
        {
            OnPlayerDied?.Invoke();
            foodSpawner.DespawnAll();
            foodBowlSpawner.Despawn();
            speedPotionSpawner.Despawn();
            slowPotionSpawner.Despawn();
            wineBottleSpawner.Despawn();
            effectManager.RemoveAll();
        }

        private void HandleGridFull()
        {
            OnGridFull?.Invoke();
        }

        private void HandlePlayerMoved()
        {
            OnPlayerMoved?.Invoke();
        }

        private void HandleReversed()
        {
            // After a reverse, the user's previously-held input is no longer meaningful
            // (since the snake's spatial frame has flipped). Resync the direction provider
            // to the snake's new direction so the next tick does not overwrite it with stale input.
            directionProvider.Initialize(_snake.CurrentDirection);
        }

        private IPickupEffect CreateFoodBowlEffect()
        {
            var count = Random.Range(3, 6);
            return new SpawnFruitsEffect(foodSpawner, _occupancyTracker, count);
        }

        private IPickupEffect CreateSpeedPotionEffect()
        {
            var speedEffect = new SpeedEffect(tickClock, speedPotionFactor);
            return new ApplyTemporaryEffectAction(effectManager, speedEffect, speedPotionDuration);
        }

        private IPickupEffect CreateSlowPotionEffect()
        {
            var slowEffect = new SlowEffect(tickClock, slowPotionFactor);
            return new ApplyTemporaryEffectAction(effectManager, slowEffect, slowPotionDuration);
        }

        private IPickupEffect CreateWineBottleEffect()
        {
            var invertEffect = new InvertControllsEffect(directionProvider);
            return new ApplyTemporaryEffectAction(effectManager, invertEffect, wineBottleDuration);
        }
    }
}