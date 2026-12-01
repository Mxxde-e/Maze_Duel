using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Put this on the Settings panel (the panel that holds the two sliders).
/// Each time the panel opens, the sliders are set to the saved volumes; moving a slider changes the volume
/// straight away and the choice is remembered. Esc closes the panel.
/// </summary>
public class VolumeSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Optional")]
    [SerializeField] private TMP_Text musicValueLabel;   // shows e.g. "70%"
    [SerializeField] private TMP_Text sfxValueLabel;
    [SerializeField] private AudioClip sfxPreview;       // a short sound played while you drag the Effects slider
    [SerializeField] private float previewCooldown = 0.2f;

    private float nextPreviewTime;

    private void OnEnable()
    {
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(GameAudio.MusicVolume);   // no event, so opening the panel changes nothing
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(GameAudio.SfxVolume);
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }
        UpdateLabels();
    }

    private void OnDisable()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
        GameAudio.Save();   // write to disk once, when the panel closes
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            gameObject.SetActive(false);
    }

    private void OnMusicChanged(float value)
    {
        GameAudio.SetMusicVolume(value);
        UpdateLabels();
    }

    private void OnSfxChanged(float value)
    {
        GameAudio.SetSfxVolume(value);
        UpdateLabels();

        // unscaled time, so the preview still works while the game is paused
        if (sfxPreview != null && Time.unscaledTime >= nextPreviewTime)
        {
            nextPreviewTime = Time.unscaledTime + previewCooldown;
            Sfx.Play(sfxPreview);
        }
    }

    private void UpdateLabels()
    {
        if (musicValueLabel != null) musicValueLabel.text = Mathf.RoundToInt(GameAudio.MusicVolume * 100f) + "%";
        if (sfxValueLabel != null) sfxValueLabel.text = Mathf.RoundToInt(GameAudio.SfxVolume * 100f) + "%";
    }
}