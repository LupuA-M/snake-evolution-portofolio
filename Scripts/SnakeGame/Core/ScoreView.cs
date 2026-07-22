using TMPro;
using UnityEngine;

namespace SnakeGame.Core
{
    public class ScoreView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private ScoreTracker scoreTracker;

        [SerializeField]
        private TextMeshProUGUI scoreText;

        private void Start()
        {
            if (scoreTracker == null || scoreText == null)
            {
                Debug.LogError("[ScoreView] Missing serialized reference.");
                enabled = false;
                return;
            }

            scoreTracker.OnScoreChanged += HandleScoreChanged;
            HandleScoreChanged(scoreTracker.Score);
        }

        private void OnDestroy()
        {
            if (scoreTracker != null) scoreTracker.OnScoreChanged -= HandleScoreChanged;
        }

        private void HandleScoreChanged(int newScore)
        {
            scoreText.text = $"Score: {newScore.ToString()}";
        }
    }
}