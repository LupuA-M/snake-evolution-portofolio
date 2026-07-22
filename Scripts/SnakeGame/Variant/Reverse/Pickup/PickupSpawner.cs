using System;
using SnakeGame.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Generic spawner for non-food items.
    /// </summary>
    public class PickupSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject pickupPrefab;

        [SerializeField]
        private PickupArbiter arbiter;

        [Header("Identity")]
        [SerializeField]
        private PickupKind kind;

        [Header("Spawn Timing")]
        [SerializeField]
        private float minSpawnDelay = 15f;

        [SerializeField]
        private float maxSpawnDelay = 30f;

        [Header("Lifetime")]
        [SerializeField]
        private float lifetime = 10f;

        private GridOccupancyTracker _occupancyTracker;
        private Func<IPickupEffect> _effectFactory;
        private Pickup _activePickup;
        private GameObject _activeObject;
        private float _nextSpawnTime;
        private bool _initialized;

        public Vector2Int? CurrentPickupPosition => _activePickup?.Position;

        private void Start()
        {
            if (arbiter == null)
            {
                Debug.LogError("[PickupSpawner] arbiter not assigned in Inspector.");
                enabled = false;
            }
        }

        public void Initialize(GridOccupancyTracker occupancyTracker, Func<IPickupEffect> effectFactory)
        {
            _occupancyTracker = occupancyTracker;
            _effectFactory = effectFactory;
            ScheduleNextSpawn();
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized) return;

            if (_activePickup != null && _activePickup.IsExpired)
            {
                DespawnActive();
                ScheduleNextSpawn();
                return;
            }

            if (_activePickup == null && Time.time >= _nextSpawnTime) TrySpawn();
        }

        public bool TryConsume(Vector2Int position)
        {
            if (_activePickup == null || _activePickup.Position != position) return false;

            _activePickup.Effect.Apply();
            DespawnActive();
            ScheduleNextSpawn();
            return true;
        }

        public void Despawn()
        {
            DespawnActive();
        }

        private void TrySpawn()
        {
            var freeCells = _occupancyTracker.GetFreeCells();

            if (!arbiter.CanSpawn(kind, freeCells.Count))
            {
                ScheduleNextSpawn();
                return;
            }

            var chosenCell = freeCells[Random.Range(0, freeCells.Count)];
            var effect = _effectFactory();
            _activePickup = new Pickup(chosenCell, effect, lifetime);
            _activeObject = Instantiate(pickupPrefab, Grid2D.CellToWorld(chosenCell, Grid2D.SnakeElevation),
                Quaternion.identity);

            arbiter.NotifySpawned(kind);

            var view = _activeObject.GetComponent<PickupView>();
            if (view != null) view.Initialize(_activePickup);
        }

        private void DespawnActive()
        {
            if (_activeObject != null) Destroy(_activeObject);
            if (_activePickup != null) arbiter.NotifyDespawned(kind);
            _activePickup = null;
            _activeObject = null;
        }

        private void ScheduleNextSpawn()
        {
            _nextSpawnTime = Time.time + Random.Range(minSpawnDelay, maxSpawnDelay);
        }
    }
}