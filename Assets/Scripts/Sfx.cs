using UnityEngine;

/// <summary>
/// Plays a one-shot sound as flat 2D audio (no distance fade), which is what a 2D game wants.
/// Usage:  Sfx.Play(clip, volume);   (does nothing if clip is null)
/// The sound lives on its own temporary object, so it keeps playing even if the thing that
/// made it (a fireball, say) is destroyed a moment later.
/// </summary>
public static class Sfx
{
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        var go = new GameObject("Sfx_" + clip.name);
        var source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;   // 2D: same loudness wherever the camera is
        source.Play();
        Object.Destroy(go, clip.length + 0.1f);
    }
}
