using System;
using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Tracks active temporary effects and their remaining duration.
    /// Each runtime type can have at most one active instance;
    /// reapplying an effect of the same type refreshes its duration without stacking.
    /// </summary>
    public class EffectManager : MonoBehaviour
    {
        private class ActiveEffect
        {
            public IEffect Effect;
            public float RemainingTime;
        }

        private readonly Dictionary<Type, ActiveEffect> _active = new();

        private readonly List<Type> _expiredBuffer = new();

        public event Action<IEffect> OnEffectApplied;
        public event Action<IEffect> OnEffectRemoved;

        /// <summary>
        /// Applies the effect for the given duration, or refreshes the
        /// duration if an effect of the same type is already active.
        /// </summary>
        public void ApplyOrRefresh(IEffect effect, float duration)
        {
            var type = effect.GetType();

            if (_active.TryGetValue(type, out var existing))
            {
                // Refresh: keep the previously applied instance and reset the timer
                existing.RemainingTime = duration;
                return;
            }

            effect.Apply();
            _active[type] = new ActiveEffect { Effect = effect, RemainingTime = duration };
            OnEffectApplied?.Invoke(effect);
        }

        /// <summary>
        /// Removes all active effects. Called when the player dies.
        /// </summary>
        public void RemoveAll()
        {
            foreach (var entry in _active.Values)
            {
                entry.Effect.Remove();
                OnEffectRemoved?.Invoke(entry.Effect);
            }

            _active.Clear();
        }

        private void Update()
        {
            if (_active.Count == 0) return;

            foreach (var kv in _active)
            {
                kv.Value.RemainingTime -= Time.deltaTime;
                if (kv.Value.RemainingTime <= 0f) _expiredBuffer.Add(kv.Key);
            }

            if (_expiredBuffer.Count == 0) return;

            foreach (var type in _expiredBuffer)
            {
                _active[type].Effect.Remove();
                OnEffectRemoved?.Invoke(_active[type].Effect);
                _active.Remove(type);
            }

            _expiredBuffer.Clear();
        }
    }
}