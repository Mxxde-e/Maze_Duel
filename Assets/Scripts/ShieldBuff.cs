using UnityEngine;

/// <summary>
/// The temporary shield. Chest adds this to the player who got the powerup; you never add it by hand.
/// While it runs, Health.Invulnerable is true, so everything that goes through Health.TakeDamage
/// (sword, fireball, and traps if they use TakeDamage) does nothing. A bubble follows the player and
/// blinks during the last moments. Picking up another shield just restarts the timer.
/// </summary>
public class ShieldBuff : MonoBehaviour
{
    private Health health;
    private float remaining;
    private GameObject bubble;
    private SpriteRenderer bubbleRenderer;
    private Transform follow;
    private Vector2 offset;

    public static void Apply(Health target, float seconds, Sprite[] bubbleFrames, Vector2 offset, float scale)
    {
        ShieldBuff buff = target.GetComponent<ShieldBuff>();
        if (buff == null) buff = target.gameObject.AddComponent<ShieldBuff>();
        buff.Begin(target, seconds, bubbleFrames, offset, scale);
    }

    /// <summary>The player's sprite object (the active fighter visual), ignoring our own effect objects.</summary>
    public static Transform FindVisual(Transform playerRoot)
    {
        foreach (SpriteRenderer r in playerRoot.GetComponentsInChildren<SpriteRenderer>())
            if (r.GetComponent<SpriteFrameAnimator>() == null) return r.transform;
        return playerRoot;
    }

    private void Begin(Health target, float seconds, Sprite[] bubbleFrames, Vector2 bubbleOffset, float scale)
    {
        health = target;
        remaining = seconds;
        offset = bubbleOffset;
        health.Invulnerable = true;
        follow = FindVisual(target.transform);

        if (bubble == null && bubbleFrames != null && bubbleFrames.Length > 0)
        {
            bubble = new GameObject("ShieldBubble");
            bubbleRenderer = bubble.AddComponent<SpriteRenderer>();
            bubbleRenderer.sortingOrder = 30;
            var anim = bubble.AddComponent<SpriteFrameAnimator>();
            anim.frames = bubbleFrames;
            anim.fps = 8f;
            anim.loop = true;
        }
        if (bubble != null)
        {
            bubble.transform.localScale = Vector3.one * scale;
            UpdateBubble();
        }
    }

    private void Update()
    {
        if (health == null) { End(); return; }

        remaining -= Time.deltaTime;   // time stops with the pause menu, so the shield pauses too
        UpdateBubble();

        // blink during the last 1.2 seconds as a warning
        if (bubbleRenderer != null)
            bubbleRenderer.enabled = remaining > 1.2f || Mathf.FloorToInt(Time.time * 10f) % 2 == 0;

        if (remaining <= 0f || health.IsDefeated) End();
    }

    private void UpdateBubble()
    {
        if (bubble == null) return;
        if (follow == null) follow = FindVisual(health.transform);
        bubble.transform.position = (Vector2)follow.position + offset;
    }

    private void End()
    {
        if (health != null) health.Invulnerable = false;
        if (bubble != null) Destroy(bubble);
        Destroy(this);
    }

    private void OnDestroy()
    {
        if (bubble != null) Destroy(bubble);
        if (health != null) health.Invulnerable = false;
    }
}