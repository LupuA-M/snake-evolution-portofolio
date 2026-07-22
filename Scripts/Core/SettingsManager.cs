using System;
using UnityEngine;

namespace Core
{
    // The SettingsManager class offers methods for changing and saving the master volume, music volume and sfx volume.
    // It also provides default values for first-time players.
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }

        private const string MasterVolumeKey = "MasterVolume";
        private const float DefaultMasterVolume = 0.3f;

        private const string MusicVolumeKey = "MusicVolume";
        private const float DefaultMusicVolume = 0.3f;

        private const string SfxVolumeKey = "SfxVolume";
        private const float DefaultSfxVolume = 0.3f;

        /// <summary>
        /// Raised whenever any volume value changes.
        /// Subscribers should re-read via Get methods to apply them.
        /// </summary>
        public event Action OnVolumeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Returns the value of the master volume from the preference file if it exists, otherwise returns 0.3
        /// </summary>
        /// <returns>The current master volume in range [0, 1]</returns>
        public float GetMasterVolume()
        {
            return PlayerPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume);
        }

        /// <summary>
        /// Saves the value of the master volume in the preference file
        /// </summary>
        /// <param name="value">The value selected by the player</param>
        public void SetMasterVolume(float value)
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MasterVolumeKey, value);
            PlayerPrefs.Save();

            OnVolumeChanged?.Invoke();
        }

        /// <summary>
        /// Returns the value of the music volume from the preference file if it exists, otherwise returns 0.3
        /// </summary>
        /// <returns>The current music volume in range [0, 1]</returns>
        public float GetMusicVolume()
        {
            return PlayerPrefs.GetFloat(MusicVolumeKey, DefaultMusicVolume);
        }

        /// <summary>
        /// Saves the value of the  music volume in the preference file
        /// </summary>
        /// <param name="value">The value selected by the player</param>
        public void SetMusicVolume(float value)
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, value);
            PlayerPrefs.Save();

            OnVolumeChanged?.Invoke();
        }

        /// <summary>
        /// Returns the value of the SFX volume from the preference file if it exists, otherwise returns 0.3
        /// </summary>
        /// <returns>The current SFX volume in range [0, 1]</returns>
        public float GetSfxVolume()
        {
            return PlayerPrefs.GetFloat(SfxVolumeKey, DefaultSfxVolume);
        }

        /// <summary>
        /// Saves the value of the SFX volume in the preference file
        /// </summary>
        /// <param name="value">The value selected by the player</param>
        public void SetSfxVolume(float value)
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxVolumeKey, value);
            PlayerPrefs.Save();

            OnVolumeChanged?.Invoke();
        }
    }
}