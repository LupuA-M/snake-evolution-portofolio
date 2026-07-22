using Core;
using UnityEngine;
using Player.HubSpecific;

namespace Hub
{
    public enum HubState
    {
        EntryMenu,
        Playing,
        Paused
    }

    public class HubStateManager : MonoBehaviour
    {
        [Header("Hub Components")]
        [SerializeField]
        private HubCameraInput cameraInput;

        [SerializeField]
        private HubSnakeHead snakeHead;

        [Header("UI Canvases")]
        [SerializeField]
        private GameObject entryMenuCanvas;

        [SerializeField]
        private GameObject pauseMenuCanvas;

        [SerializeField]
        private GameObject optionsPanel;

        private HubState _state;

        private void Start()
        {
            // Ensure overlays start hidden
            if (pauseMenuCanvas != null) pauseMenuCanvas.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(false);

            var hasPlayedBefore = !string.IsNullOrEmpty(GameContext.Instance.LastGameVariant);
            SetState(hasPlayedBefore ? HubState.Playing : HubState.EntryMenu);
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;

            switch (_state)
            {
                case HubState.Playing: SetState(HubState.Paused); break;
                case HubState.Paused: SetState(HubState.Playing); break;
            }
        }

        private void SetState(HubState next)
        {
            ExitState(_state);
            _state = next;
            EnterState(next);
        }

        private void ExitState(HubState current)
        {
            switch (current)
            {
                case HubState.EntryMenu:
                    if (entryMenuCanvas != null) entryMenuCanvas.SetActive(false);
                    break;
                case HubState.Paused:
                    if (pauseMenuCanvas != null) pauseMenuCanvas.SetActive(false);
                    break;
            }
        }

        private void EnterState(HubState next)
        {
            switch (next)
            {
                case HubState.EntryMenu:
                    if (entryMenuCanvas != null) entryMenuCanvas.SetActive(true);
                    cameraInput.SetActive(false);
                    snakeHead.SetActive(false);
                    break;

                case HubState.Playing:
                    cameraInput.SetActive(true);
                    snakeHead.SetActive(true);
                    break;

                case HubState.Paused:
                    if (pauseMenuCanvas != null) pauseMenuCanvas.SetActive(true);
                    cameraInput.SetActive(false);
                    snakeHead.SetActive(false);
                    break;
            }
        }

        public void OnPlayClicked()
        {
            SetState(HubState.Playing);
        }

        public void OnResumeClicked()
        {
            SetState(HubState.Playing);
        }

        public void OnOptionsClicked()
        {
            if (optionsPanel != null) optionsPanel.SetActive(true);
        }

        public void OnBackClicked()
        {
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }

        public void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}