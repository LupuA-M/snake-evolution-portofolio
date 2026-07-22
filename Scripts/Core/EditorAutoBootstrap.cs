using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    public static class EditorAutoBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureBootScene()
        {
#if UNITY_EDITOR
            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.name != "Boot")
            {
                Debug.Log("[EditorAutoBootstrap] Started from " + activeScene.name
                                                                + ", loading Boot first...");
                _intendedScene = activeScene.name;
                SceneManager.LoadScene("Boot");
            }
#endif
        }

#if UNITY_EDITOR
        private static string _intendedScene;
        public static string GetIntendedScene()
        {
            return _intendedScene;
        }
#endif
    }
}