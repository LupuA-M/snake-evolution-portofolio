using UnityEngine;
using System;

namespace SnakeGame.Core
{
    public class SpeedRamp : MonoBehaviour, ITickClockModifier
    {
        [Header("References")]
        // Unity can't serialize interface fields, so we must cast to ISnakeGameplay.
        [SerializeField]
        private MonoBehaviour gameplaySource;

        [SerializeField]
        private TickClock tickClock;

        [Header("Settings")]
        [SerializeField]
        private int foodPerTickDecrease = 5;

        [SerializeField]
        private float speedFactor = 0.9f;

        [SerializeField]
        private float minInterval = 0.5f;

        private ISnakeGameplay _gameplay;
        private int _foodCount;
        private float _factor = 1f;

        public float Factor => _factor;
        public event Action OnSpeedIncreased;

        private void Start()
        {
            if (foodPerTickDecrease < 1)
            {
                Debug.LogError("[SpeedRamp] foodPerTickDecrease must be >= 1.");
                enabled = false;
                return;
            }

            if (tickClock == null)
            {
                Debug.LogError("[SpeedRamp] tickClock needs to be assigned.");
                enabled = false;
                return;
            }

            _gameplay = gameplaySource as ISnakeGameplay;
            if (_gameplay == null)
            {
                Debug.LogError("[SpeedRamp] gameplaySource does not implement ISnakeGameplay.");
                enabled = false;
                return;
            }

            _gameplay.OnFoodEaten += HandleFoodEaten;
            tickClock.AddModifier(this);
        }

        private void OnDestroy()
        {
            if (_gameplay != null) _gameplay.OnFoodEaten -= HandleFoodEaten;
            if (tickClock != null) tickClock.RemoveModifier(this);
        }

        private void HandleFoodEaten()
        {
            _foodCount++;
            if (_foodCount % foodPerTickDecrease != 0) return;

            if (_factor <= minInterval) return;

            var current = tickClock.Interval;
            if (current <= minInterval) return;

            _factor = Mathf.Max(_factor * speedFactor, minInterval);
            OnSpeedIncreased?.Invoke();
        }
    }
}