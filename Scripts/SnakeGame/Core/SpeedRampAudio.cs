using Core;
using UnityEngine;

namespace SnakeGame.Core
{
    public class SpeedRampAudio : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private SpeedRamp speedRamp;

        [SerializeField]
        private AudioClip tickUpdateSfx;

        private void Start()
        {
            if (speedRamp != null) speedRamp.OnSpeedIncreased += HandleSpeedIncreased;
        }

        private void OnDestroy()
        {
            if (speedRamp != null) speedRamp.OnSpeedIncreased -= HandleSpeedIncreased;
        }

        private void HandleSpeedIncreased()
        {
            if (tickUpdateSfx != null) AudioManager.Instance.PlaySfx(tickUpdateSfx);
        }
    }
}