using Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SnakeGame.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Won
    }

    public class GameStateManager : MonoBehaviour
    {
        [SerializeField]
        private string variantName = "Classic";

        [Header("References")]
        // Unity can't serialize interface fields, so we cast to ISnakeGameplay in Start.
        [SerializeField]
        private MonoBehaviour gameplaySource;

        [SerializeField]
        private TickClock tickClock;

        [SerializeField]
        private ScoreTracker scoreTracker;

        [Header("UI")]
        [SerializeField]
        private GameObject pauseMenu;

        [SerializeField]
        private GameObject gameOverScreen;

        [SerializeField]
        private GameObject optionsPanel;

        [SerializeField]
        private TextMeshProUGUI gameOverTitleText;

        private ISnakeGameplay _gameplay;
        private GameState _state = GameState.Playing;

        public GameState CurrentState => _state;

        private void Start()
        {
            _gameplay = gameplaySource as ISnakeGameplay;

            if (_gameplay == null)
            {
                Debug.LogError("[GameStateManager] gameplaySource does not implement ISnakeGameplay.");
                return;
            }

            _gameplay.OnPlayerDied += HandlePlayerDied;
            _gameplay.OnGridFull += HandleGridFull;

            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (gameOverScreen != null) gameOverScreen.SetActive(false);
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_state == GameState.Playing) SetState(GameState.Paused);
                else if (_state == GameState.Paused) SetState(GameState.Playing);
            }
        }

        private void OnDestroy()
        {
            if (_gameplay != null)
            {
                _gameplay.OnPlayerDied -= HandlePlayerDied;
                _gameplay.OnGridFull -= HandleGridFull;
            }

            Time.timeScale = 1f;
        }

        private void HandlePlayerDied()
        {
            SetState(GameState.GameOver);
        }

        private void HandleGridFull()
        {
            SetState(GameState.Won);
        }


        private void SetState(GameState nextState)
        {
            if (_state == nextState) return;

            ExitState(_state);
            _state = nextState;
            EnterState(nextState);
        }

        private void ExitState(GameState currentState)
        {
            switch (currentState)
            {
                case GameState.Paused:
                    Time.timeScale = 1f;
                    if (pauseMenu != null) pauseMenu.SetActive(false);
                    break;
            }
        }

        private void EnterState(GameState nextState)
        {
            switch (nextState)
            {
                case GameState.Playing:
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    if (pauseMenu != null) pauseMenu.SetActive(true);
                    break;

                case GameState.GameOver:
                    tickClock.Pause();
                    ScoreManager.Instance.SubmitScore(variantName, scoreTracker.Score);
                    GameContext.Instance.SetLastGameVariant(variantName);
                    if (gameOverTitleText != null) gameOverTitleText.text = "Game Over!";
                    if (gameOverScreen != null) gameOverScreen.SetActive(true);
                    break;

                case GameState.Won:
                    tickClock.Pause();
                    ScoreManager.Instance.SubmitScore(variantName, scoreTracker.Score);
                    GameContext.Instance.SetLastGameVariant(variantName);
                    if (gameOverTitleText != null) gameOverTitleText.text = "You Win!";
                    if (gameOverScreen != null) gameOverScreen.SetActive(true);
                    break;
            }
        }

        public void OnResumeClicked()
        {
            SetState(GameState.Playing);
        }

        public void OnTryAgainClicked()
        {
            Time.timeScale = 1f;
            SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void OnBackToHubClicked()
        {
            Time.timeScale = 1f;
            GameContext.Instance.SetLastGameVariant(variantName);
            SceneLoader.Instance.LoadScene("Hub");
        }

        public void OnOptionsClicked()
        {
            if (optionsPanel != null) optionsPanel.SetActive(true);
        }

        public void OnBackClicked()
        {
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }
    }
}