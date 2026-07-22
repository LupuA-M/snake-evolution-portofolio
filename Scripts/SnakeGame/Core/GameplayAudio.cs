using Core;
using SnakeGame.Variant.Reverse.Pickup;
using UnityEngine;

namespace SnakeGame.Core
{
    /// <summary>
    /// Decides what sound is playing based on gameplay actions
    /// </summary>
    public class GameplayAudio : MonoBehaviour
    {
        [Header("Source")]
        // Unity can't serialize interface fields so we need to cast to ISnakeGameplay in Start.
        [SerializeField]
        private MonoBehaviour gameplaySource;

        [SerializeField]
        private EffectManager effectManager;

        [Header("Music")]
        [SerializeField]
        private AudioClip gameplayMusic;

        [Header("SFX")]
        [SerializeField]
        private AudioClip moveSfx;

        [SerializeField]
        private AudioClip eatSfx;

        [SerializeField]
        private AudioClip deathSfx;

        [SerializeField]
        private AudioClip potionSfx;

        private ISnakeGameplay _gameplay;

        private void Start()
        {
            _gameplay = gameplaySource as ISnakeGameplay;
            if (_gameplay == null)
            {
                Debug.LogError("[GameplayAudio] gameplaySource does not implement ISnakeGameplay.");
                return;
            }

            if (effectManager != null) effectManager.OnEffectApplied += HandleEffectApplied;

            _gameplay.OnPlayerMoved += HandlePlayerMoved;
            _gameplay.OnPlayerDied += HandlePlayerDeath;
            _gameplay.OnFoodEaten += HandleFoodEaten;

            if (gameplayMusic != null) AudioManager.Instance.PlayMusic(gameplayMusic);
        }

        private void OnDestroy()
        {
            if (_gameplay != null)
            {
                _gameplay.OnPlayerMoved -= HandlePlayerMoved;
                _gameplay.OnPlayerDied -= HandlePlayerDeath;
                _gameplay.OnFoodEaten -= HandleFoodEaten;
            }

            if (effectManager != null) effectManager.OnEffectApplied -= HandleEffectApplied;
        }

        private void HandlePlayerMoved()
        {
            if (moveSfx != null) AudioManager.Instance.PlaySfx(moveSfx);
        }

        private void HandlePlayerDeath()
        {
            if (deathSfx != null) AudioManager.Instance.PlaySfx(deathSfx);
            AudioManager.Instance.StopMusic();
        }

        private void HandleFoodEaten()
        {
            if (eatSfx != null) AudioManager.Instance.PlaySfx(eatSfx);
        }

        private void HandleEffectApplied(IEffect e)
        {
            var clip = potionSfx;
            if (clip != null) AudioManager.Instance.PlaySfx(clip);
        }
    }
}