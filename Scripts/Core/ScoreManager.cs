using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Class defining methods to retrieve and store the scores of game variants
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        private static readonly string[] GameVariants = { "Classic", "Reverse" };

        private Dictionary<string, ScoreEntry> _scores = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            LoadAllScores();
        }

        /// <summary>
        /// Returns the last score for the given variant, or 0 if no score has been recorded.
        /// </summary>
        /// <param name="gameVariant">Name of the game variant.</param>
        public int GetLastScore(string gameVariant)
        {
            return _scores.TryGetValue(gameVariant, out var entry) ? entry.LastScore : 0;
        }

        /// <summary>
        /// Returns the high score for the given variant, or 0 if no score has been recorded.
        /// </summary>
        /// <param name="gameVariant">Name of the game variant.</param>
        public int GetHighScore(string gameVariant)
        {
            return _scores.TryGetValue(gameVariant, out var entry) ? entry.HighScore : 0;
        }

        /// <summary>
        /// Records a score for the given variant. Always update LastScore,
        /// and HighScore if the new score is greater. Call when a play session ends.
        /// </summary>
        /// <param name="gameVariant">Name of the game variant.</param>
        /// <param name="score">Score earned by player.</param>
        public void SubmitScore(string gameVariant, int score)
        {
            if (!_scores.TryGetValue(gameVariant, out var entry))
            {
                entry = new ScoreEntry();
                _scores[gameVariant] = entry;
            }

            entry.LastScore = score;

            SaveLastScore(gameVariant, score);

            if (score > entry.HighScore)
            {
                entry.HighScore = score;
                SaveHighScore(gameVariant, score);
            }
        }

        private void LoadAllScores()
        {
            foreach (var variant in GameVariants)
            {
                var highScore = PlayerPrefs.GetInt(FormatHighScorePrefKey(variant), 0);
                var lastScore = PlayerPrefs.GetInt(FormatLastScorePrefKey(variant), 0);

                _scores[variant] = new ScoreEntry { HighScore = highScore, LastScore = lastScore };
            }

            Debug.Log($"[ScoreManager] Loaded scores for {GameVariants.Length} game variants.");
        }

        private void SaveLastScore(string gameVariant, int lastScore)
        {
            PlayerPrefs.SetInt(FormatLastScorePrefKey(gameVariant), lastScore);
            PlayerPrefs.Save();

            Debug.Log($"[ScoreManager] Saved new last score for {gameVariant}: {lastScore}");
        }

        private void SaveHighScore(string gameVariant, int highScore)
        {
            PlayerPrefs.SetInt(FormatHighScorePrefKey(gameVariant), highScore);
            PlayerPrefs.Save();

            Debug.Log($"[ScoreManager] Saved new high score for {gameVariant}: {highScore}");
        }

        private string FormatHighScorePrefKey(string gameVariant)
        {
            return $"HighScore_{gameVariant}";
        }

        private string FormatLastScorePrefKey(string gameVariant)
        {
            return $"LastScore_{gameVariant}";
        }
    }
}