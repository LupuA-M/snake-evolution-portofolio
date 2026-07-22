using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hub
{
    public class OptionsPanelController : MonoBehaviour
    {
        [Header("Sliders")]
        [SerializeField]
        private Slider masterSlider;

        [SerializeField]
        private Slider musicSlider;

        [SerializeField]
        private Slider sfxSlider;

        private void OnEnable()
        {
            if (SettingsManager.Instance == null)
            {
                Debug.LogError("[OptionsPanelController] SettingsManager not available.");
                return;
            }

            // Sync sliders to current values without firing onValueChanged,
            // to avoid a feedback loop into SettingsManager + OnVolumeChanged.
            masterSlider.SetValueWithoutNotify(SettingsManager.Instance.GetMasterVolume());
            musicSlider.SetValueWithoutNotify(SettingsManager.Instance.GetMusicVolume());
            sfxSlider.SetValueWithoutNotify(SettingsManager.Instance.GetSfxVolume());
        }

        public void OnMasterChanged(float value)
        {
            SettingsManager.Instance.SetMasterVolume(value);
        }

        public void OnMusicChanged(float value)
        {
            SettingsManager.Instance.SetMusicVolume(value);
        }

        public void OnSfxChanged(float value)
        {
            SettingsManager.Instance.SetSfxVolume(value);
        }
    }
}