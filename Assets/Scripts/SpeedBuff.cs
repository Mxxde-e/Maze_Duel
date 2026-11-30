using UnityEngine;

/// <summary>
/// The temporary speed boost. Chest adds this to the player who got the powerup; you never add it by hand.
/// It multiplies the player's PlayerMovement speed for a few seconds, then puts the original speed back.
/// Picking up another one just restarts the timer (it never stacks), because the original speed is only
/// remembered the first time. An aura at the player's feet blinks in the last moments as a warning.
/// </summary>
public class SpeedBuff : MonoBehaviour
{
    private PlayerMovement movement;
    private float originalSpeed;
    private bool active;
    private float remaining;
    private GameObject aura;
    private SpriteRenderer auraRenderer;
    private Transform follow;
    private Vector2 offset;

    public static void Apply(PlayerMovement target, float multiplier, float seconds,
                             Sprite[] auraFrames, Vector2 offset, float scale)
    {
        SpeedBuff buff = target.GetComponent<SpeedBuff>();
        if (buff == null) buff = target.gameObject.AddComponent<SpeedBuff>();
        buff.Begin(target, multiplier, seconds, auraFrames, offset, scale);
    }

    private void Begin(PlayerMovement target, float multiplier, float seconds,
                       Sprite[] auraFrames, Vector2 auraOffset, float scale)
    {
        movement = target;
        offset = auraOffset;

        // Remember the real speed only once, so picking up a second boost can't make the speed compound.
        if (!active)
        {
            originalSpeed = movement.MoveSpeed;
            active = true;
        }
        movement.SetMoveSpeed(originalSpeed * multiplier);
        remaining = seconds;
        follow = ShieldBuff.FindVisual(target.transform);

        if (aura == null && auraFrames != null && auraFrames.Length > 0)
        {
            aura = new GameObject("SpeedAura");
            auraRenderer = aura.AddComponent<SpriteRenderer>();
            auraRenderer.sortingOrder = 29;   // just under the shield bubble (30)
            var anim = aura.AddComponent<SpriteFrameAnimator>();
            anim.frames = auraFrames;
            anim.fps = 8f;
            anim.loop = true;
        }
        if (aura != null)
        {
            aura.transform.localScale = Vector3.one * scale;
            UpdateAura();
        }
    }

    private void Update()
    {
        if (movement == null) { End(); return; }

        remaining -= Time.deltaTime;   // time stops with the pause menu, so the boost pauses too
        UpdateAura();

        // blink during the last 1.2 seconds as a warning
        if (auraRenderer != null)
            auraRenderer.enabled = remaining > 1.2f || Mathf.FloorToInt(Time.time * 10f) % 2 == 0;

        if (remaining <= 0f) End();
    }

    private void UpdateAura()
    {
        if (aura == null) return;
        if (follow == null) follow = ShieldBuff.FindVisual(movement.transform);
        aura.transform.position = (Vector2)follow.position + offset;
    }

    private void End()
    {
        Restore();
        Destroy(this);
    }

    private void Restore()
    {
        if (active && movement != null) movement.SetMoveSpeed(originalSpeed);
        active = false;
        if (aura != null) Destroy(aura);
    }

    private void OnDestroy()
    {
        Restore();
    }
}
