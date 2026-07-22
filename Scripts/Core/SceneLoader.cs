using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Core
{
    // The SceneLoader class offers methods for loading scenes with a fade-to-black transition.
    // It also supports a one-time splash variant used by Bootstrap to show the institutional logo.
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        // Default transition timings. Bootstrap's splash uses dedicated values.
        private const float FadeDuration = 0.3f;
        private const int OverlaySortingOrder = 9999;

        private Image _blackOverlay;
        private Image _splashLogo;
        private GraphicRaycaster _raycaster;
        private bool _isTransitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            BuildOverlay();
        }

        public void LoadScene(string sceneName)
        {
            if (_isTransitioning)
            {
                Debug.LogWarning(
                    $"[SceneLoader] LoadScene('{sceneName}') ignored — a transition is already in progress.");
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        public void LoadSceneWithSplash(string sceneName, Sprite logo, float logoFadeIn, float logoHold,
            float logoFadeOut)
        {
            if (_isTransitioning)
            {
                Debug.LogWarning(
                    $"[SceneLoader] LoadSceneWithSplash('{sceneName}') ignored — a transition is already in progress.");
                return;
            }

            StartCoroutine(LoadSceneWithSplashRoutine(sceneName, logo, logoFadeIn, logoHold, logoFadeOut));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            _isTransitioning = true;
            _raycaster.enabled = true;

            yield return FadeOverlay(_blackOverlay, 1f, FadeDuration);
            Debug.Log("[SceneLoader] Loading scene: " + sceneName);
            SceneManager.LoadScene(sceneName);
            yield return FadeOverlay(_blackOverlay, 0f, FadeDuration);

            _raycaster.enabled = false;
            _isTransitioning = false;
        }

        private IEnumerator LoadSceneWithSplashRoutine(string sceneName, Sprite logo, float logoFadeIn, float logoHold,
            float logoFadeOut)
        {
            _isTransitioning = true;
            _raycaster.enabled = true;

            // Black overlay starts already opaque so the splash appears on a clean black background
            SetOverlayAlpha(_blackOverlay, 1f);
            _splashLogo.sprite = logo;
            SetOverlayAlpha(_splashLogo, 0f);

            yield return FadeOverlay(_splashLogo, 1f, logoFadeIn);
            yield return new WaitForSecondsRealtime(logoHold);
            yield return FadeOverlay(_splashLogo, 0f, logoFadeOut);

            Debug.Log("[SceneLoader] Loading scene: " + sceneName);
            SceneManager.LoadScene(sceneName);
            yield return FadeOverlay(_blackOverlay, 0f, FadeDuration);

            _raycaster.enabled = false;
            _isTransitioning = false;
        }

        private IEnumerator FadeOverlay(Image target, float targetAlpha, float duration)
        {
            // unscaledDeltaTime so transitions work even when Time.timeScale is 0 (paused gameplay).
            var startAlpha = target.color.a;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                SetOverlayAlpha(target, Mathf.Lerp(startAlpha, targetAlpha, t));
                yield return null;
            }

            SetOverlayAlpha(target, targetAlpha);
        }

        private static void SetOverlayAlpha(Image image, float alpha)
        {
            var color = image.color;
            color.a = alpha;
            image.color = color;
        }

        private void BuildOverlay()
        {
            // Canvas hosts both the black fade rectangle and the splash logo.
            // GraphicRaycaster blocks user input while a transition is in progress;
            // disabled at rest so the overlay never intercepts clicks meant for in-scene UI.
            var canvasGo = new GameObject("SceneLoaderCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = OverlaySortingOrder;
            canvasGo.AddComponent<CanvasScaler>();
            _raycaster = canvasGo.AddComponent<GraphicRaycaster>();
            _raycaster.enabled = false;

            _blackOverlay = CreateFullscreenImage(canvasGo.transform, "BlackOverlay", Color.black);
            SetOverlayAlpha(_blackOverlay, 0f);

            _splashLogo = CreateFullscreenImage(canvasGo.transform, "SplashLogo", Color.white);
            _splashLogo.preserveAspect = true;
            _splashLogo.raycastTarget = false;
            SetOverlayAlpha(_splashLogo, 0f);
        }

        private static Image CreateFullscreenImage(Transform parent, string objectName, Color color)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }
    }
}