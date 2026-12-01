using System;
using UnityEngine;

/// <summary>
/// The player's volume settings (music and sound effects), remembered between sessions with PlayerPrefs.
/// Sliders write to it; Sfx.Play and AudioVolumeFollower read from it.
/// The sliders store a plain 0..1 value. The "Gain" values are what actually gets applied to audio:
/// squaring the slider makes the middle of the slider sound like half volume instead of nearly full,
/// because our ears hear loudness on a curve, not a straight line.
/// </summary>
public static class GameAudio
{
    private const string MusicKey = "audio.music";
    private const string SfxKey = "audio.sfx";

    private static bool loaded;
    private static float music = 1f;
    private static float sfx = 1f;

    /// <summary>Raised whenever either volume changes, so audio sources can update straight away.</summary>
    public static event Action Changed;

    public static float MusicVolume { get { Load(); return music; } }
    public static float SfxVolume { get { Load(); return sfx; } }

    public static float MusicGain => MusicVolume * MusicVolume;
    public static float SfxGain => SfxVolume * SfxVolume;

    public static void SetMusicVolume(float value)
    {
        Load();
        music = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicKey, music);
        Changed?.Invoke();
    }

    public static void SetSfxVolume(float value)
    {
        Load();
        sfx = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, sfx);
        Changed?.Invoke();
    }

    /// <summary>Writes the settings to disk. VolumeSettingsUI calls this when the settings panel closes.</summary>
    public static void Save()
    {
        PlayerPrefs.Save();
    }

    private static void Load()
    {
        if (loaded) return;
        music = PlayerPrefs.GetFloat(MusicKey, 1f);
        sfx = PlayerPrefs.GetFloat(SfxKey, 1f);
        loaded = true;
    }
}
