using UnityEngine;

/// <summary>
/// Plays a one-shot sound as flat 2D audio (no distance fade), which is what a 2D game wants.
/// Usage:  Sfx.Play(clip, volume);   (does nothing if clip is null)
/// The sound lives on its own temporary object, so it keeps playing even if the thing that
/// made it (a fireball, say) is destroyed a moment later.
/// The player's "Effects" volume setting (GameAudio) is applied here, so every sound that goes
/// through Sfx.Play respects the settings menu automatically.
/// </summary>
public static class Sfx
{
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        float gain = GameAudio.SfxGain;   // the settings-menu effects volume
        if (gain <= 0f) return;           // effects muted, so don't even create the sound

        var go = new GameObject("Sfx_" + clip.name);
        var source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume * gain;
        source.spatialBlend = 0f;         // 2D: same loudness wherever the camera is
        source.Play();
        Object.Destroy(go, clip.length + 0.1f);
    }
}