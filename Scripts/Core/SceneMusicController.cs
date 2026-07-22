using UnityEngine;

namespace Core
{
    public class SceneMusicController : MonoBehaviour
    {
        [SerializeField]
        private AudioClip musicClip;

        private void Start()
        {
            if (musicClip == null)
            {
                Debug.LogWarning($"[SceneMusicController] No music clip assigned in {gameObject.scene.name}.");
                return;
            }

            AudioManager.Instance.PlayMusic(musicClip);
        }
    }
}