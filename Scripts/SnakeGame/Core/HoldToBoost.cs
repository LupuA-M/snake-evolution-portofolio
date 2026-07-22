using UnityEngine;

namespace SnakeGame.Core
{
    /// <summary>
    /// A tick modifier that speeds up the snake while the Shift key is held.
    /// Factor changes are reflected on the next tick interval lookup.
    /// </summary>
    public class HoldToBoost : MonoBehaviour, ITickClockModifier
    {
        [Header("References")]
        [SerializeField]
        private TickClock tickClock;

        [Header("Settings")]
        [SerializeField]
        private float boostFactor = 0.5f;

        private float _factor = 1f;
        public float Factor => _factor;

        private void Start()
        {
            if (tickClock == null)
            {
                Debug.LogError("[HoldToBoost] tickClock not assigned.");
                enabled = false;
                return;
            }

            tickClock.AddModifier(this);
        }

        private void OnDestroy()
        {
            if (tickClock != null) tickClock.RemoveModifier(this);
        }

        private void Update()
        {
            var pressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            _factor = pressed ? boostFactor : 1f;
        }
    }
}