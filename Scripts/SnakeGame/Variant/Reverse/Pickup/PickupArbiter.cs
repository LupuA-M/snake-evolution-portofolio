using System;
using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Centralizes spawn permission rules for all PickupSpawners in the scene.
    /// </summary>
    public class PickupArbiter : MonoBehaviour
    {
        [Serializable]
        public class ExclusionPair
        {
            public PickupKind a;
            public PickupKind b;
        }

        [Header("Rules")]
        [SerializeField]
        private List<ExclusionPair> exclusions = new();

        [SerializeField]
        private int freeCellThreshold = 10;

        private readonly HashSet<PickupKind> _active = new();

        /// <summary>
        /// Returns true if a pickup of the given kind is allowed to spawn now.
        /// </summary>
        public bool CanSpawn(PickupKind kind, int currentFreeCellCount)
        {
            if (_active.Contains(kind)) return false;
            if (currentFreeCellCount < freeCellThreshold) return false;

            foreach (var pair in exclusions)
            {
                if (pair.a == kind && _active.Contains(pair.b)) return false;
                if (pair.b == kind && _active.Contains(pair.a)) return false;
            }

            return true;
        }

        public void NotifySpawned(PickupKind kind)
        {
            _active.Add(kind);
        }

        public void NotifyDespawned(PickupKind kind)
        {
            _active.Remove(kind);
        }
    }
}