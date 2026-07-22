using System;
using UnityEngine;

namespace SnakeGame.Core
{
    public class ScoreTracker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        // Unity can't serialize interface-typed field in the Inspector View, so the
        // field is typed as MonoBehaviour and cast to ISnakeGameplay at runtime.
        private MonoBehaviour gameplaySource;

        private ISnakeGameplay _gameplay;

        private int _score;
        public int Score => _score;

        public event Action<int> OnScoreChanged;

        private void Start()
        {
            _gameplay = gameplaySource as ISnakeGameplay;
            if (_gameplay == null)
            {
                Debug.LogError("[ScoreTracker] gameplaySource does not implement ISnakeGameplay");
                return;
            }

            _gameplay.OnFoodEaten += HandleFoodEaten;
        }

        private void OnDestroy()
        {
            if (_gameplay != null) _gameplay.OnFoodEaten -= HandleFoodEaten;
        }

        private void HandleFoodEaten()
        {
            _score++;
            OnScoreChanged?.Invoke(_score);
        }
    }
}