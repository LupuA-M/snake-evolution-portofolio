using Core;
using TMPro;
using UnityEngine;

namespace Hub
{
    /// <summary>
    /// Displays the high score and last score for a snake variant on a
    /// world-space TextMeshPro label near a portal.
    /// Rotates to face the camera horizontally.
    /// </summary>
    [RequireComponent(typeof(TextMeshPro))]
    public class PortalScoreLabel : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("Snake variant name to display scores for. Must match GameContext keys.")]
        [SerializeField]
        private string variantName = "Classic";

        [Tooltip("Format string for the label. {0} = high score, {1} = last score.")] [SerializeField]
        private string format = "HIGH SCORE: {0}\nLAST SCORE: {1}";

        private TextMeshPro _text;
        private Transform _cameraTransform;

        private void Awake()
        {
            _text = GetComponent<TextMeshPro>();
        }

        private void Start()
        {
            // Cache the main camera transform for billboard logic
            if (Camera.main != null)
                _cameraTransform = Camera.main.transform;
            else
                Debug.LogWarning($"[PortalScoreLabel] No Camera.main found for billboard on '{name}'.");

            RefreshLabel();
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null) return;

            var directionToCamera = _cameraTransform.position - transform.position;
            directionToCamera.y = 0f; // Lock Y rotation only

            if (directionToCamera.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(-directionToCamera);
        }

        private void RefreshLabel()
        {
            if (ScoreManager.Instance == null)
            {
                Debug.LogWarning("[PortalScoreLabel] ScoreManager not available.");
                _text.text = "-";
                return;
            }

            var highScore = ScoreManager.Instance.GetHighScore(variantName);
            var lastScore = ScoreManager.Instance.GetLastScore(variantName);

            _text.text = string.Format(format, highScore, lastScore);
        }
    }
}