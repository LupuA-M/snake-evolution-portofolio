using System;
using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Core
{
    public class TickClock : MonoBehaviour
    {
        [SerializeField]
        private float baseInterval = 0.15f;

        [SerializeField]
        private float minInterval = 0.05f;

        public float Interval => baseInterval;

        /// <summary>
        /// Effective tick interval: base * product(modifier.Factor),
        /// clamped to minInterval. Recomputed on access.
        /// </summary>
        public float EffectiveInterval
        {
            get
            {
                var interval = baseInterval;
                foreach (var modifier in _modifiers) interval *= modifier.Factor;
                return Mathf.Max(interval, minInterval);
            }
        }

        /// <summary>
        /// Progress through the current tick. Normalized to [0, 1].
        /// Returns 0 right after a tick fires, approaches 1 just before the next tick.
        /// Returns 0 while the clock is paused.
        /// </summary>
        public float Progress => _isRunning ? Mathf.Clamp01(_accumulator / _currentTickInterval) : 0f;

        private float _accumulator;
        private float _currentTickInterval;
        private bool _isRunning = true;
        private readonly List<ITickClockModifier> _modifiers = new();

        public event Action OnTick;

        private void Awake()
        {
            _currentTickInterval = EffectiveInterval;
        }

        private void Update()
        {
            if (!_isRunning) return;

            _accumulator += Time.deltaTime;
            if (_accumulator >= _currentTickInterval)
            {
                _accumulator -= _currentTickInterval;
                _currentTickInterval = EffectiveInterval; // Snapshot for the next tick
                OnTick?.Invoke();
            }
        }

        public void Pause()
        {
            _isRunning = false;
        }

        public void Resume()
        {
            _isRunning = true;
        }

        public void AddModifier(ITickClockModifier modifier)
        {
            if (modifier == null) return;
            _modifiers.Add(modifier);
        }

        public void RemoveModifier(ITickClockModifier modifier)
        {
            _modifiers.Remove(modifier);
        }
    }
}