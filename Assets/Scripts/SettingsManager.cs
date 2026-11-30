using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource musicSource;

    [Header("UI")]
    public Slider volumeSlider;

    public Toggle muteToggle;

    public TextMeshProUGUI volumePercentText;

    private void Start()
    {
        if (musicSource == null)
        {
            Debug.LogError(
                "Music not assigned!");

            return;
        }

        volumeSlider.minValue = 0;
        volumeSlider.maxValue = 100;

        volumeSlider.value =
            musicSource.volume * 100f;

        muteToggle.isOn =
            musicSource.mute;

        UpdateVolumeText(
            volumeSlider.value);
    }

    public void SetVolume(float value)
    {
        if (musicSource == null)
            return;

        musicSource.volume =
            value / 100f;

        UpdateVolumeText(value);
    }

    public void SetMute(bool muted)
    {
        if (musicSource == null)
            return;

        musicSource.mute = muted;
    }

    private void UpdateVolumeText(float value)
    {
        if (volumePercentText == null)
            return;

        volumePercentText.text =
            Mathf.RoundToInt(value) + "%";
    }
}
