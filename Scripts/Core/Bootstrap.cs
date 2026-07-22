using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    // The Boot scene is the first scene that is opened when the program runs.
    // The Bootstrap script initializes the following object, which are persistent throughout the program's runtime:
    // SettingsManager, AudioManager, GameContext, SceneLoader, ScoreManager.
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField]
        private string firstSceneToLoad = "Hub";

        [Header("Splash")]
        [SerializeField]
        private Sprite institutionLogo;

        [SerializeField]
        private float logoFadeIn = 0.5f;

        [SerializeField]
        private float logoHold = 1f;

        [SerializeField]
        private float logoFadeOut = 0.3f;

        private void Awake()
        {
            Debug.Log("[Bootstrap] Initializing persistent systems...");

            CreatePersistentManager<SettingsManager>("SettingsManager");
            CreatePersistentManager<AudioManager>("AudioManager");
            CreatePersistentManager<GameContext>("GameContext");
            CreatePersistentManager<SceneLoader>("SceneLoader");
            CreatePersistentManager<ScoreManager>("ScoreManager");

            var sceneToLoad = firstSceneToLoad;
#if UNITY_EDITOR
            var intended = EditorAutoBootstrap.GetIntendedScene();
            if (!string.IsNullOrEmpty(intended)) sceneToLoad = intended;
#endif

            Debug.Log("[Bootstrap] Loading " + sceneToLoad);

            if (institutionLogo != null)
                SceneLoader.Instance.LoadSceneWithSplash(sceneToLoad, institutionLogo, logoFadeIn, logoHold,
                    logoFadeOut);
            else
                SceneLoader.Instance.LoadScene(sceneToLoad);
        }

        private void CreatePersistentManager<T>(string objectName) where T : Component
        {
            var go = new GameObject(objectName);
            go.AddComponent<T>();
            DontDestroyOnLoad(go);
            Debug.Log($"[Bootstrap] {objectName} initialized");
        }
    }
}