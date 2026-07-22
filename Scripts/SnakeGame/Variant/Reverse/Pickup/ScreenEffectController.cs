using UnityEngine;
using UnityEngine.Rendering;

namespace SnakeGame.Variant.Reverse.Pickup
{
    public class ScreenEffectController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private EffectManager effectManager;

        [Header("Volumes")]
        [SerializeField]
        private Volume wineBottleVolume;

        [SerializeField]
        private Volume speedPotionVolume;

        [SerializeField]
        private Volume slowPotionVolume;

        [SerializeField]
        private float fadeDuration = 0.3f;

        private float _wineTargetWeight;
        private float _speedTargetWeight;
        private float _slowTargetWeight;

        private void Start()
        {
            effectManager.OnEffectApplied += HandleEffectApplied;
            effectManager.OnEffectRemoved += HandleEffectRemoved;

            wineBottleVolume.weight = 0f;
            speedPotionVolume.weight = 0f;
            slowPotionVolume.weight = 0f;
        }

        private void OnDestroy()
        {
            if (effectManager == null) return;
            effectManager.OnEffectApplied -= HandleEffectApplied;
            effectManager.OnEffectRemoved -= HandleEffectRemoved;
        }

        private void Update()
        {
            var step = Time.deltaTime / fadeDuration;
            wineBottleVolume.weight = Mathf.MoveTowards(wineBottleVolume.weight, _wineTargetWeight, step);
            speedPotionVolume.weight = Mathf.MoveTowards(speedPotionVolume.weight, _speedTargetWeight, step);
            slowPotionVolume.weight = Mathf.MoveTowards(slowPotionVolume.weight, _slowTargetWeight, step);
        }

        private void HandleEffectApplied(IEffect e)
        {
            SetTarget(e, 1f);
        }

        private void HandleEffectRemoved(IEffect e)
        {
            SetTarget(e, 0f);
        }

        private void SetTarget(IEffect e, float value)
        {
            switch (e)
            {
                case InvertControllsEffect: _wineTargetWeight = value; break;
                case SpeedEffect: _speedTargetWeight = value; break;
                case SlowEffect: _slowTargetWeight = value; break;
            }
        }
    }
}