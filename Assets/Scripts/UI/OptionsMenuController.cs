using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Controla los deslizadores de volumen de música y efectos.
    /// </summary>
    public class OptionsMenuController : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Text musicValueText;
        [SerializeField] private Text sfxValueText;

        private void OnEnable()
        {
            float m = SaveSystem.GetMusicVolume();
            float s = SaveSystem.GetSfxVolume();

            if (musicSlider != null)
            {
                musicSlider.SetValueWithoutNotify(m);
                musicSlider.onValueChanged.RemoveAllListeners();
                musicSlider.onValueChanged.AddListener(OnMusicChanged);
            }

            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(s);
                sfxSlider.onValueChanged.RemoveAllListeners();
                sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            }

            UpdateLabels(m, s);
        }

        private void OnMusicChanged(float value)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
            else SaveSystem.SetMusicVolume(value);

            UpdateLabels(value, sfxSlider != null ? sfxSlider.value : SaveSystem.GetSfxVolume());
        }

        private void OnSfxChanged(float value)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
            else SaveSystem.SetSfxVolume(value);

            UpdateLabels(musicSlider != null ? musicSlider.value : SaveSystem.GetMusicVolume(), value);
        }

        private void UpdateLabels(float music, float sfx)
        {
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(music * 100)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(sfx * 100)}%";
        }

        public void OnTestSfx()
        {
            AudioManager.Instance?.PlayCollect();
        }
    }
}
