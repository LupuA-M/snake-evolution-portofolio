using UnityEngine;

namespace Core
{
    // The AudioManager class offers methods for playing music and sfx.    
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
        }

        private void Start()
        {
            ApplyVolumesFromSettings();

            SettingsManager.Instance.OnVolumeChanged += ApplyVolumesFromSettings;
        }

        private void OnDestroy()
        {
            if (SettingsManager.Instance != null) SettingsManager.Instance.OnVolumeChanged -= ApplyVolumesFromSettings;
        }

        private void ApplyVolumesFromSettings()
        {
            var master = SettingsManager.Instance.GetMasterVolume();
            var music = SettingsManager.Instance.GetMusicVolume();
            var sfx = SettingsManager.Instance.GetSfxVolume();

            _musicSource.volume = master * music;
            _sfxSource.volume = master * sfx;
        }

        /// <summary>
        /// Plays an audio clip on loop, meant for music
        /// </summary>
        /// <param name="clip">Music clip</param>
        public void PlayMusic(AudioClip clip)
        {
            if (clip == _musicSource.clip && _musicSource.isPlaying) return;

            _musicSource.clip = clip;
            _musicSource.Play();

            Debug.Log("[AudioManager] Playing music: " + (clip != null ? clip.name : "null"));
            // TODO: Add crossfade effect when changing music clips
        }

        /// <summary>
        /// Stops a music audio clip from playing
        /// </summary>
        public void StopMusic()
        {
            _musicSource.Stop();
        }

        /// <summary>
        /// Plays a sound effect
        /// </summary>
        /// <param name="clip">Audio clip</param>
        public void PlaySfx(AudioClip clip)
        {
            if (clip == null) return;
            _sfxSource.PlayOneShot(clip);
        }
    }
}