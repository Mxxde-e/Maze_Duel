using UnityEngine;

/// <summary>
/// Makes an AudioSource obey the settings-menu volume.
///   - On BackgroundMusic: Channel = Music
///   - On any other looping sound that isn't played through Sfx.Play (torch crackle, ambience...): Channel = Sfx
/// The AudioSource's own Volume in the Inspector is treated as its loudest level (when the slider is full).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioVolumeFollower : MonoBehaviour
{
    public enum Channel { Music, Sfx }

    [SerializeField] private Channel channel = Channel.Music;

    private AudioSource source;
    private float baseVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;   // remembered once, so the slider scales from your chosen level
    }

    private void OnEnable()
    {
        GameAudio.Changed += Apply;
        Apply();
    }

    private void OnDisable()
    {
        GameAudio.Changed -= Apply;
    }

    private void Apply()
    {
        if (source == null) return;
        source.volume = baseVolume * (channel == Channel.Music ? GameAudio.MusicGain : GameAudio.SfxGain);
    }
}